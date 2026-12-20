const toggle = document.querySelector(".menu-toggle");
const nav = document.querySelector(".main-nav");
toggle?.addEventListener("click", () => {
  const isOpen = nav.classList.toggle("open");
  toggle.setAttribute("aria-expanded", String(isOpen));
  toggle.setAttribute("aria-label", isOpen ? "Fechar menu" : "Abrir menu");
  toggle.textContent = isOpen ? "×" : "☰";
});
document.querySelectorAll(".main-nav a").forEach(link => {
  link.addEventListener("click", () => {
    nav.classList.remove("open");
    toggle?.setAttribute("aria-expanded", "false");
    if (toggle) { toggle.textContent = "☰"; toggle.setAttribute("aria-label", "Abrir menu"); }
  });
});
const yearElement = document.getElementById("year");

if (yearElement) {
    yearElement.textContent = new Date().getFullYear();
}

// Upload de imagens do painel administrativo para o Google Cloud Storage.
document.addEventListener("click", async (event) => {
    const button = event.target.closest("[data-media-upload]");
    if (!button) return;
    const field = document.getElementById(button.dataset.target);
    const container = button.closest("label, .admin-field");
    const fileInput = container?.querySelector("[data-media-file]");
    const status = container?.querySelector("[data-media-status]");
    const preview = container?.querySelector("[data-media-preview]");
    const file = fileInput?.files?.[0];
    if (!file || !field) {
        if (status) status.textContent = "Selecione uma imagem antes de enviar.";
        return;
    }
    const form = button.closest("form");
    const token = form?.querySelector('input[name="__RequestVerificationToken"]')?.value;
    const data = new FormData();
    data.append("file", file);
    button.disabled = true;
    if (status) status.textContent = "Enviando imagem...";
    try {
        const response = await fetch("/admin/midias/upload", {
            method: "POST",
            body: data,
            headers: token ? { "RequestVerificationToken": token } : {}
        });
        const result = await response.json();
        if (!response.ok) throw new Error(result.message || "Falha no envio.");
        if (field.id === "Body") {
            const editor = field;
            const markdownImage = `![${file.name.replace(/\\.[^.]+$/, "")}](${result.url})`;
            editor.setRangeText(markdownImage, editor.selectionStart, editor.selectionEnd, "end");
            editor.focus();
            editor.dispatchEvent(new Event("input", { bubbles: true }));
        } else {
            field.value = result.url;
            if (preview) { preview.src = result.url; preview.hidden = false; }
        }
        if (status) status.textContent = "Imagem enviada. Salve o cadastro para guardar a alteração.";
    } catch (error) {
        if (status) status.textContent = error.message || "Não foi possível enviar a imagem.";
    } finally {
        button.disabled = false;
    }
});
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-media-preview]").forEach(preview => {
        const field = preview.parentElement?.querySelector('input[id="CoverImage"], input[id="Image"]');
        if (field?.value) { preview.src = field.value; preview.hidden = false; }
        else preview.hidden = true;
    });
});

// Editor Markdown: toolbar, inserções no cursor e pré-visualização local.
document.addEventListener("click", (event) => {
    const editor = document.querySelector("[data-markdown-editor]");
    if (!editor) return;
    const button = event.target.closest("[data-md-prefix], [data-md-wrap], [data-md-link], [data-md-reference], [data-md-preview-toggle]");
    if (!button) return;

    if (button.hasAttribute("data-md-preview-toggle")) {
        const preview = document.querySelector("[data-markdown-preview]");
        if (preview.hidden) {
            preview.innerHTML = simpleMarkdownPreview(editor.value);
            preview.hidden = false;
            editor.hidden = true;
            button.textContent = "Voltar ao texto";
        } else {
            preview.hidden = true;
            editor.hidden = false;
            button.textContent = "Pré-visualizar";
        }
        return;
    }

    const start = editor.selectionStart;
    const end = editor.selectionEnd;
    const selected = editor.value.slice(start, end);
    let before = "", after = "", replacement = selected;
    if (button.dataset.mdPrefix !== undefined) {
        before = button.dataset.mdPrefix;
        replacement = selected || "Escreva aqui";
    } else if (button.dataset.mdWrap !== undefined) {
        before = after = button.dataset.mdWrap;
        replacement = selected || "texto";
    } else if (button.hasAttribute("data-md-link")) {
        before = "[";
        after = "](https://)";
        replacement = selected || "texto do link";
    } else if (button.hasAttribute("data-md-reference")) {
        before = "**Referência bíblica:** ";
        replacement = selected || "Livro 1:1";
    }
    editor.setRangeText(before + replacement + after, start, end, "select");
    editor.focus();
    editor.dispatchEvent(new Event("input", { bubbles: true }));
});

function simpleMarkdownPreview(markdown) {
    const escape = value => value.replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;");
    return markdown.split(/\n{2,}/).map(block => {
        const safe = escape(block.trim());
        if (!safe) return "";
        if (safe.startsWith("### ")) return `<h3>${safe.slice(4)}</h3>`;
        if (safe.startsWith("## ")) return `<h2>${safe.slice(3)}</h2>`;
        if (safe.startsWith("> ")) return `<blockquote><p>${safe.slice(2)}</p></blockquote>`;
        if (safe.startsWith("- ")) return `<ul>${safe.split("\n").map(line => `<li>${line.replace(/^- /, "")}</li>`).join("")}</ul>`;
        return `<p>${safe.replaceAll("\n", "<br>")}</p>`;
    }).join("");
}

// Copia URLs da biblioteca de mídias.
document.addEventListener("click", async (event) => {
    const button = event.target.closest("[data-copy-url]");
    if (!button) return;
    const url = button.dataset.copyUrl;
    const original = button.textContent;
    try {
        await navigator.clipboard.writeText(url);
        button.textContent = "Copiado!";
    } catch {
        const field = button.closest(".media-card-content")?.querySelector(".media-url-field");
        if (field) { field.focus(); field.select(); document.execCommand("copy"); button.textContent = "Copiado!"; }
        else button.textContent = "Selecione a URL";
    }
    window.setTimeout(() => button.textContent = original, 1800);
});


// Analytics first-party, opcional e condicionado ao consentimento do visitante.
(() => {
    const consentKey = "eff.analytics.consent.v1";
    const visitorKey = "eff.analytics.visitor.v1";
    const banner = document.getElementById("analytics-consent");
    const body = document.body;
    const analyticsEnabled = body.dataset.analyticsEnabled === "true";

    const getConsent = () => {
        try { return localStorage.getItem(consentKey); }
        catch { return "unavailable"; }
    };

    const getVisitorId = () => {
        try {
            let id = localStorage.getItem(visitorKey);
            if (!id) {
                id = crypto.randomUUID();
                localStorage.setItem(visitorKey, id);
            }
            return id;
        } catch {
            return null;
        }
    };

    const classifyDevice = () => {
        const ua = navigator.userAgent || "";
        if (/iPad|Tablet|PlayBook|Silk/i.test(ua)) return "tablet";
        if (/Mobi|Android|iPhone|iPod/i.test(ua)) return "mobile";
        return "desktop";
    };

    const internalPreviousPath = () => {
        try {
            if (!document.referrer) return null;
            const referrer = new URL(document.referrer);
            if (referrer.origin !== window.location.origin) return null;
            return referrer.pathname;
        } catch { return null; }
    };

    const referrerHost = () => {
        try {
            if (!document.referrer) return null;
            const referrer = new URL(document.referrer);
            return referrer.origin === window.location.origin ? null : referrer.hostname;
        } catch { return null; }
    };

    const sendEvent = (eventType, contentId, contentTitle, guide = null) => {
        const visitorId = getVisitorId();
        if (!visitorId) return;
        const payload = {
            eventType,
            visitorId,
            path: window.location.pathname,
            previousPath: internalPreviousPath(),
            contentId: contentId || null,
            contentTitle: contentTitle || null,
            referrerHost: referrerHost(),
            deviceType: classifyDevice(),
            journeyId: guide?.journeyId || null,
            secondChoiceId: guide?.secondChoiceId || null,
            thirdChoiceId: guide?.thirdChoiceId || null
        };
        try {
            fetch("/analytics/event", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload),
                keepalive: true,
                credentials: "same-origin"
            }).catch(() => {});
        } catch { /* analytics não deve afetar a navegação */ }
    };

    const trackCurrentPage = () => {
        if (getConsent() !== "accepted") return;
        sendEvent(
            body.dataset.analyticsEvent || "page_view",
            body.dataset.analyticsContentId,
            body.dataset.analyticsContentTitle
        );
    };

    if (analyticsEnabled && banner) {
        const consent = getConsent();
        if (consent !== "accepted" && consent !== "rejected" && consent !== "unavailable") {
            banner.hidden = false;
        }
        document.getElementById("analytics-accept")?.addEventListener("click", () => {
            try { localStorage.setItem(consentKey, "accepted"); } catch {}
            banner.hidden = true;
            trackCurrentPage();
        });
        document.getElementById("analytics-reject")?.addEventListener("click", () => {
            try { localStorage.setItem(consentKey, "rejected"); } catch {}
            banner.hidden = true;
        });
    }

    if (analyticsEnabled && getConsent() === "accepted") trackCurrentPage();

    document.getElementById("analytics-change-consent")?.addEventListener("click", () => {
        try { localStorage.removeItem(consentKey); } catch {}
        if (banner) banner.hidden = false;
    });

    document.querySelectorAll("form[data-guide-auto-submit]").forEach(form => {
        form.addEventListener("submit", () => {
            if (getConsent() !== "accepted") return;
            const selected = form.querySelector('input[name="SelectedChoiceId"]:checked');
            if (!selected) return;
            const step = form.dataset.guideStep || form.querySelector('input[name="CurrentStep"]')?.value;
            if (step === "entry") {
                sendEvent("guide_journey_selected", null, null, { journeyId: selected.value });
            } else if (step === "second") {
                sendEvent("guide_second_choice", null, null, {
                    journeyId: form.dataset.journeyId,
                    secondChoiceId: selected.value
                });
            } else if (step === "third") {
                sendEvent("guide_third_choice", null, null, {
                    journeyId: form.dataset.journeyId,
                    secondChoiceId: form.dataset.secondChoiceId,
                    thirdChoiceId: selected.value
                });
            }
        });
    });

    const resultElement = document.querySelector("[data-guide-result]");
    if (resultElement && getConsent() === "accepted") {
        sendEvent("guide_result", null, null, {
            journeyId: resultElement.dataset.journeyId,
            secondChoiceId: resultElement.dataset.secondChoiceId,
            thirdChoiceId: resultElement.dataset.thirdChoiceId
        });
    }

    document.querySelectorAll('a[href*="wa.me"], a.whatsapp-button').forEach(link => {
        link.addEventListener("click", () => {
            if (analyticsEnabled && getConsent() === "accepted") sendEvent("whatsapp_click", null, null);
        });
    });
})();
