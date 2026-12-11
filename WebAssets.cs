using System.Text.Json;

namespace ZunoDesktop;

internal static class WebAssets
{
    public static string BuildSplashHtml(string logoHtml)
    {
        return $$"""
<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8"/>
<style>
  html, body {
    margin: 0; padding: 0; width: 100%; height: 100%;
    background: #000000; color: #ffffff;
    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Inter, sans-serif;
    overflow: hidden;
    user-select: none;
  }

  #zuno-splash {
    position: fixed; inset: 0;
    background: radial-gradient(circle at 50% 44%, rgba(255, 255, 255, 0.045) 0%, #000000 66%);
    z-index: 20;
    opacity: 1;
  }

  .logo-stage {
    position: fixed;
    left: 50%;
    top: 44%;
    transform: translate(-50%, -50%);
    width: 92px; height: 92px;
    display: flex; align-items: center; justify-content: center;
    animation: enterLogo 620ms cubic-bezier(0.16, 1, 0.3, 1) both;
  }
  .logo-ring {
    position: absolute; inset: -10px;
    border-radius: 28px;
    border: 1px solid rgba(255, 255, 255, 0.16);
    animation: ringPulse 2.4s ease-in-out infinite;
    transition: transform 220ms cubic-bezier(0.22, 1, 0.36, 1), opacity 220ms ease;
    pointer-events: none;
  }
  .logo-wrap {
    position: relative; width: 92px; height: 92px;
    animation: logoFloat 2.8s ease-in-out infinite alternate;
    transition: transform 220ms cubic-bezier(0.22, 1, 0.36, 1);
  }
  .logo {
    width: 100%; height: 100%; border-radius: 22px;
    object-fit: contain; display: block;
    box-shadow: 0 14px 36px rgba(0, 0, 0, 0.85), 0 0 0 1px rgba(255, 255, 255, 0.08);
  }
  .logo-glow {
    position: absolute; inset: -18px;
    background: radial-gradient(circle, rgba(255, 255, 255, 0.14) 0%, rgba(255, 255, 255, 0) 70%);
    filter: blur(14px); border-radius: 50%; z-index: -1;
  }

  .splash-lower {
    position: fixed;
    left: 50%;
    top: calc(44% + 74px);
    transform: translateX(-50%);
    display: flex; flex-direction: column; align-items: center; gap: 22px;
    transition: opacity 220ms cubic-bezier(0.4, 0, 0.2, 1), transform 240ms cubic-bezier(0.4, 0, 0.2, 1);
  }

  .brand-block {
    display: flex; flex-direction: column; align-items: center; gap: 6px;
    opacity: 0; animation: fadeUp 500ms cubic-bezier(0.16, 1, 0.3, 1) 160ms forwards;
  }
  .wordmark {
    font-size: 23px; font-weight: 800;
    letter-spacing: 0.52em; text-indent: 0.52em;
    color: #ffffff;
  }
  .submark {
    font-size: 11px; font-weight: 500;
    letter-spacing: 0.24em; text-indent: 0.24em;
    color: rgba(255, 255, 255, 0.42);
    text-transform: uppercase;
  }

  .progress-wrap {
    display: flex; flex-direction: column; align-items: center; gap: 10px;
    opacity: 0; animation: fadeUp 500ms cubic-bezier(0.16, 1, 0.3, 1) 260ms forwards;
  }
  .progress-container {
    width: 268px; height: 3px;
    background: rgba(255, 255, 255, 0.1);
    border-radius: 999px; overflow: hidden; position: relative;
  }
  .progress-bar {
    height: 100%; width: 0%;
    background: linear-gradient(90deg, rgba(255, 255, 255, 0.55) 0%, #ffffff 65%, #ffffff 100%);
    border-radius: 999px;
    position: relative;
    box-shadow: 0 0 14px rgba(255, 255, 255, 0.55);
    will-change: width;
  }
  .progress-bar::after {
    content: '';
    position: absolute; top: 50%; right: 0;
    width: 28px; height: 100%;
    transform: translateY(-50%);
    background: linear-gradient(90deg, transparent, rgba(255, 255, 255, 0.95));
    filter: blur(2px);
  }
  .progress-meta {
    width: 268px;
    display: flex; justify-content: space-between; align-items: center;
    font-size: 11px; color: rgba(255, 255, 255, 0.45);
    letter-spacing: 0.06em;
    font-variant-numeric: tabular-nums;
  }

  #zuno-splash.handoff .splash-lower {
    opacity: 0;
    transform: translate(-50%, 10px);
    pointer-events: none;
  }
  #zuno-splash.handoff .logo-wrap {
    animation: none;
    transform: translateY(0px) scale(1);
  }
  #zuno-splash.handoff .logo-ring {
    animation: none;
    transform: scale(1);
    opacity: 0.5;
  }

  @keyframes logoFloat {
    from { transform: translateY(0px) scale(1); }
    to   { transform: translateY(-3px) scale(1.03); }
  }
  @keyframes ringPulse {
    0%, 100% { transform: scale(1); opacity: 0.35; }
    50% { transform: scale(1.05); opacity: 0.72; }
  }
  @keyframes enterLogo {
    from { opacity: 0; transform: translate(-50%, calc(-50% + 10px)) scale(0.95); }
    to   { opacity: 1; transform: translate(-50%, -50%) scale(1); }
  }
  @keyframes fadeUp {
    from { opacity: 0; transform: translateY(10px); }
    to   { opacity: 1; transform: translateY(0); }
  }
</style>
</head>
<body>
  <div id="zuno-splash">
    <div class="logo-stage">
      <div class="logo-ring"></div>
      <div class="logo-wrap">
        <div class="logo-glow"></div>
        {{logoHtml}}
      </div>
    </div>
    <div class="splash-lower">
      <div class="brand-block">
        <div class="wordmark">ZUNO</div>
        <div class="submark">Desktop Experience</div>
      </div>
      <div class="progress-wrap">
        <div class="progress-container">
          <div class="progress-bar" id="zuno-bar"></div>
        </div>
        <div class="progress-meta">
          <span id="zuno-status">Preparing workspace</span>
          <span id="zuno-pct">0%</span>
        </div>
      </div>
    </div>
  </div>

  <script>
    {{BuildShellOverlayJs(AppConfig.AppVersion, splashOnly: true)}}
  </script>
  <script>
    (function () {
      const MIN_MS = {{AppConfig.MinSplashMs}};
      const MAX_WAIT_MS = {{AppConfig.MaxSplashWaitMs}};
      const bar = document.getElementById('zuno-bar');
      const splash = document.getElementById('zuno-splash');
      const pctEl = document.getElementById('zuno-pct');
      const statusEl = document.getElementById('zuno-status');

      const startTime = performance.now();
      let currentPct = 0;
      let siteReady = false;
      let finishing = false;
      let finishStart = 0;
      let finishFromPct = 0;
      let handoffSent = false;

      function easeOutCubic(t) { return 1 - Math.pow(1 - t, 3); }

      function triggerHandoff() {
        if (handoffSent) return;
        handoffSent = true;
        if (pctEl) pctEl.textContent = '100%';
        if (bar) bar.style.width = '100%';
        if (statusEl) statusEl.textContent = 'Opening Zuno';
        splash.classList.add('handoff');
        setTimeout(() => {
          try {
            window.chrome.webview.postMessage(JSON.stringify({ cmd: 'splash_handoff' }));
          } catch (_) {}
        }, 250);
      }

      window.__zunoSetSiteReady = function () { siteReady = true; };

      function frame(now) {
        if (handoffSent) return;
        const elapsed = now - startTime;

        if (!finishing) {
          if (elapsed < MIN_MS) {
            const t = Math.min(1, elapsed / MIN_MS);
            currentPct = easeOutCubic(t) * 88;
            if (statusEl) {
              if (t < 0.35) statusEl.textContent = 'Preparing workspace';
              else if (t < 0.72) statusEl.textContent = 'Loading Zuno';
              else statusEl.textContent = 'Syncing interface';
            }
          } else if (siteReady || elapsed >= MAX_WAIT_MS) {
            finishing = true;
            finishStart = now;
            finishFromPct = currentPct;
            if (statusEl) statusEl.textContent = 'Starting session';
          } else {
            const extra = (elapsed - MIN_MS) / 1000;
            const target = 88 + 8 * (1 - Math.exp(-extra * 0.65));
            currentPct = Math.max(currentPct, Math.min(96, target));
            if (statusEl) statusEl.textContent = 'Connecting to Zuno...';
          }
        }

        if (finishing) {
          const ft = Math.min(1, (now - finishStart) / 240);
          currentPct = finishFromPct + (100 - finishFromPct) * easeOutCubic(ft);
          if (bar) bar.style.width = currentPct.toFixed(2) + '%';
          if (pctEl) pctEl.textContent = Math.min(100, Math.round(currentPct)) + '%';
          if (ft >= 1) { triggerHandoff(); return; }
        } else {
          if (bar) bar.style.width = currentPct.toFixed(2) + '%';
          if (pctEl) pctEl.textContent = Math.min(99, Math.round(currentPct)) + '%';
        }

        requestAnimationFrame(frame);
      }

      requestAnimationFrame(frame);
    })();
  </script>
</body>
</html>
""";
    }

    public static string BuildCurtainScript(string logoHtml, string launchId)
    {
        return $$"""
(function () {
    if (window.top !== window.self) return;
    if (window.__zunoCurtainInstalled) return;
    if (location.protocol !== 'https:' && location.protocol !== 'http:') return;
    window.__zunoCurtainInstalled = true;

    const SESSION_KEY = 'zuno_launched_{{launchId}}';
    let isInitial = true;
    try { isInitial = !sessionStorage.getItem(SESSION_KEY); } catch (_) {}

    const root = document.documentElement;
    if (!root) return;
    root.classList.add('zuno-pre-reveal');

    const css = `
        html.zuno-pre-reveal { background: #000000 !important; }
        html.zuno-pre-reveal body {
            opacity: 0 !important;
            transform: scale(0.976) !important;
            transform-origin: 50% 48% !important;
            will-change: opacity, transform;
        }
        html.zuno-revealing body {
            opacity: 1 !important;
            transform: scale(1) !important;
            transform-origin: 50% 48% !important;
            transition: opacity 720ms cubic-bezier(0.16, 1, 0.3, 1),
                        transform 780ms cubic-bezier(0.16, 1, 0.3, 1) !important;
        }
        html.zuno-revealing-fast body {
            opacity: 1 !important;
            transform: scale(1) !important;
            transform-origin: 50% 48% !important;
            transition: opacity 380ms cubic-bezier(0.22, 1, 0.36, 1),
                        transform 420ms cubic-bezier(0.22, 1, 0.36, 1) !important;
        }
        #zuno-curtain {
            position: fixed; inset: 0;
            background: radial-gradient(circle at 50% 44%, rgba(255, 255, 255, 0.045) 0%, #000000 66%);
            z-index: 2147483640;
            opacity: 1;
            pointer-events: auto;
            user-select: none;
            transition: opacity {{AppConfig.RevealDurationMs}}ms cubic-bezier(0.22, 1, 0.36, 1);
            will-change: opacity;
        }
        #zuno-curtain.fast {
            background: #000000;
            transition: opacity 380ms cubic-bezier(0.22, 1, 0.36, 1);
        }
        #zuno-curtain.revealing { opacity: 0; pointer-events: none; }
        .zuno-curtain-stage {
            position: fixed; left: 50%; top: 44%;
            transform: translate(-50%, -50%);
            width: 92px; height: 92px;
            display: flex; align-items: center; justify-content: center;
            pointer-events: none;
        }
        .zuno-curtain-ring {
            position: absolute; inset: -10px;
            border-radius: 28px;
            border: 1px solid rgba(255, 255, 255, 0.16);
            opacity: 0.5; transform: scale(1);
            transition: transform 520ms cubic-bezier(0.16, 1, 0.3, 1), opacity 460ms ease;
        }
        .zuno-curtain-burst {
            position: absolute; inset: -16px;
            border-radius: 50%;
            border: 1.5px solid rgba(255, 255, 255, 0.35);
            opacity: 0; transform: scale(0.85);
        }
        .zuno-curtain-logo-wrap {
            position: relative; width: 92px; height: 92px;
            transform: translateY(0px) scale(1); opacity: 1;
            transition: transform 480ms cubic-bezier(0.22, 1, 0.36, 1), opacity 420ms ease, filter 460ms ease;
            will-change: transform, opacity, filter;
        }
        .zuno-curtain-logo-wrap .logo {
            width: 100%; height: 100%; border-radius: 22px;
            object-fit: contain; display: block;
            box-shadow: 0 14px 36px rgba(0, 0, 0, 0.85), 0 0 0 1px rgba(255, 255, 255, 0.08);
        }
        .zuno-curtain-glow {
            position: absolute; inset: -18px;
            background: radial-gradient(circle, rgba(255, 255, 255, 0.14) 0%, rgba(255, 255, 255, 0) 70%);
            filter: blur(14px); border-radius: 50%; z-index: -1;
        }
        #zuno-curtain.revealing .zuno-curtain-logo-wrap {
            transform: translateY(-10px) scale(1.16);
            opacity: 0; filter: blur(8px);
        }
        #zuno-curtain.revealing .zuno-curtain-ring {
            transform: scale(1.52); opacity: 0;
        }
        #zuno-curtain.revealing .zuno-curtain-burst {
            animation: zunoCurtainPulse 640ms cubic-bezier(0.16, 1, 0.3, 1) forwards;
        }
        @keyframes zunoCurtainPulse {
            0% { opacity: 0.55; transform: scale(0.88); }
            100% { opacity: 0; transform: scale(2.85); }
        }
    `;

    const style = document.createElement('style');
    style.id = 'zuno-curtain-css';
    style.textContent = css;
    root.appendChild(style);

    const curtain = document.createElement('div');
    curtain.id = 'zuno-curtain';
    if (!isInitial) {
        curtain.classList.add('fast');
    } else {
        curtain.innerHTML = `
            <div class="zuno-curtain-stage">
                <div class="zuno-curtain-burst"></div>
                <div class="zuno-curtain-ring"></div>
                <div class="zuno-curtain-logo-wrap">
                    <div class="zuno-curtain-glow"></div>
                    {{logoHtml}}
                </div>
            </div>
        `;
    }
    root.appendChild(curtain);

    let revealed = false;
    const observer = new MutationObserver(() => {
        if (revealed) return;
        if (!document.getElementById('zuno-curtain-css')) root.appendChild(style);
        if (!document.getElementById('zuno-curtain')) root.appendChild(curtain);
    });
    observer.observe(root, { childList: true });

    window.__zunoPlayReveal = function (fastMode) {
        if (revealed) return;
        revealed = true;
        observer.disconnect();
        try { sessionStorage.setItem(SESSION_KEY, '1'); } catch (_) {}

        const useFast = !!fastMode || !isInitial;
        if (useFast) curtain.classList.add('fast');

        requestAnimationFrame(() => {
            requestAnimationFrame(() => {
                root.classList.remove('zuno-pre-reveal');
                root.classList.add(useFast ? 'zuno-revealing-fast' : 'zuno-revealing');
                curtain.classList.add('revealing');
            });
        });

        const cleanupDelay = useFast ? 480 : {{AppConfig.RevealDurationMs + 120}};
        setTimeout(() => {
            curtain.remove();
            style.remove();
            root.classList.remove('zuno-pre-reveal', 'zuno-revealing', 'zuno-revealing-fast');
        }, cleanupDelay);
    };

    if (!isInitial) {
        const autoReveal = () => setTimeout(() => window.__zunoPlayReveal(true), 90);
        if (document.readyState === 'complete') autoReveal();
        else window.addEventListener('load', autoReveal, { once: true });
    } else {
        setTimeout(() => {
            if (!revealed) window.__zunoPlayReveal(false);
        }, {{AppConfig.MaxSplashWaitMs + 2500}});
    }
})();
""";
    }

    public static string BuildReadinessProbeJs()
    {
        return $$"""
(function () {
    if (window.__zunoReadinessSent) return;
    const notify = () => {
        if (window.__zunoReadinessSent) return;
        window.__zunoReadinessSent = true;
        try {
            window.chrome.webview.postMessage(JSON.stringify({ cmd: 'site_ready' }));
        } catch (_) {}
    };

    const settle = () => {
        const fontsReady = (document.fonts && document.fonts.ready)
            ? Promise.race([document.fonts.ready, new Promise(r => setTimeout(r, 450))])
            : Promise.resolve();
        fontsReady.then(() => {
            requestAnimationFrame(() => {
                requestAnimationFrame(() => {
                    setTimeout(notify, {{AppConfig.SiteHydrateHoldMs}});
                });
            });
        });
    };

    if (document.readyState === 'complete') settle();
    else window.addEventListener('load', settle, { once: true });
})();
""";
    }

    public static string BuildShellOverlayJs(string appVersion, bool splashOnly = false)
    {
        var verJson = JsonSerializer.Serialize(appVersion);
        var zunoUrlJson = JsonSerializer.Serialize(AppConfig.ZunoUrl);
        var splashFlag = splashOnly ? "true" : "false";

        return $$"""
(function () {
    if (document.getElementById('zuno-toolbar')) return;

    const IS_SPLASH = {{splashFlag}};
    const APP_VERSION = {{verJson}};
    const ZUNO_URL = {{zunoUrlJson}};

    const post = (payload) => {
        try {
            if (window.chrome && window.chrome.webview) {
                window.chrome.webview.postMessage(JSON.stringify(payload));
            }
        } catch (_) {}
    };

    const css = `
        ::-webkit-scrollbar { display: none !important; }

        #zuno-drag-region {
            position: fixed; top: 0; left: 10px; right: 290px; height: 34px;
            z-index: 2147483643;
            cursor: default;
            user-select: none;
        }

        .zuno-edge {
            position: fixed;
            z-index: 2147483644;
            user-select: none;
        }
        .zuno-edge-n  { top: 0; left: 8px; right: 8px; height: 6px; cursor: ns-resize; }
        .zuno-edge-s  { bottom: 0; left: 8px; right: 8px; height: 6px; cursor: ns-resize; }
        .zuno-edge-w  { top: 8px; bottom: 8px; left: 0; width: 6px; cursor: ew-resize; }
        .zuno-edge-e  { top: 8px; bottom: 8px; right: 0; width: 6px; cursor: ew-resize; }
        .zuno-edge-nw { top: 0; left: 0; width: 10px; height: 10px; cursor: nwse-resize; }
        .zuno-edge-ne { top: 0; right: 0; width: 10px; height: 10px; cursor: nesw-resize; }
        .zuno-edge-sw { bottom: 0; left: 0; width: 10px; height: 10px; cursor: nesw-resize; }
        .zuno-edge-se { bottom: 0; right: 0; width: 12px; height: 12px; cursor: nwse-resize; }

        #zuno-toolbar {
            position: fixed; top: 14px; right: 16px;
            display: flex; align-items: center; gap: 5px; padding: 5px;
            background: rgba(14, 14, 16, 0.76);
            backdrop-filter: blur(22px) saturate(160%);
            -webkit-backdrop-filter: blur(22px) saturate(160%);
            border: 1px solid rgba(255, 255, 255, 0.12);
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.55);
            z-index: 2147483645;
            transition: background 0.2s ease, border-color 0.2s ease;
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Inter, sans-serif;
        }
        #zuno-toolbar:hover {
            background: rgba(20, 20, 24, 0.9);
            border-color: rgba(255, 255, 255, 0.2);
        }

        .zuno-btn {
            all: unset; width: 31px; height: 31px;
            display: flex; align-items: center; justify-content: center;
            border-radius: 10px; color: rgba(255, 255, 255, 0.76);
            cursor: pointer; transition: all 0.16s ease;
            position: relative;
        }
        .zuno-btn:hover { background: rgba(255, 255, 255, 0.15); color: #ffffff; }
        .zuno-btn:active { transform: scale(0.88); }
        .zuno-btn.active {
            background: rgba(255, 255, 255, 0.22);
            color: #ffffff;
            box-shadow: inset 0 0 0 1px rgba(255, 255, 255, 0.25);
        }
        .zuno-btn.has-badge::after {
            content: '';
            position: absolute; top: 6px; right: 6px;
            width: 6px; height: 6px; border-radius: 50%;
            background: #22c55e;
            box-shadow: 0 0 8px rgba(34, 197, 94, 0.9);
        }
        .zuno-btn svg { width: 15px; height: 15px; pointer-events: none; display: block; flex-shrink: 0; }
        .zuno-btn.spin svg { animation: zuno-spin 550ms cubic-bezier(.4, 0, .2, 1); }
        .zuno-btn.danger:hover { background: rgba(239, 68, 68, 0.88); color: #ffffff; }
        .zuno-divider { width: 1px; height: 18px; background: rgba(255, 255, 255, 0.12); margin: 0 2px; }
        @keyframes zuno-spin { from { transform: rotate(0deg); } to { transform: rotate(360deg); } }

        /* Glass Modal Backdrop (Close Confirmation & Settings) */
        .zuno-modal-backdrop {
            position: fixed; inset: 0;
            background: rgba(0, 0, 0, 0.62);
            backdrop-filter: blur(12px);
            -webkit-backdrop-filter: blur(12px);
            z-index: 2147483647;
            display: none; align-items: center; justify-content: center;
            opacity: 0;
            transition: opacity 220ms ease;
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Inter, sans-serif;
            color: #ffffff;
            user-select: none;
        }
        .zuno-modal-backdrop.open { display: flex; }
        .zuno-modal-backdrop.visible { opacity: 1; }

        .zuno-modal {
            width: 420px; max-width: calc(100vw - 32px);
            background: linear-gradient(180deg, rgba(24, 24, 28, 0.96) 0%, rgba(14, 14, 17, 0.98) 100%);
            border: 1px solid rgba(255, 255, 255, 0.14);
            border-radius: 22px;
            padding: 24px;
            box-shadow: 0 28px 70px rgba(0, 0, 0, 0.85), inset 0 1px 0 rgba(255, 255, 255, 0.08);
            transform: translateY(14px) scale(0.96);
            transition: transform 260ms cubic-bezier(0.16, 1, 0.3, 1);
        }
        .zuno-modal-backdrop.visible .zuno-modal {
            transform: translateY(0) scale(1);
        }

        .zuno-modal-top {
            display: flex; align-items: flex-start; gap: 14px; margin-bottom: 16px;
        }
        .zuno-modal-icon {
            width: 42px; height: 42px; border-radius: 13px; flex-shrink: 0;
            background: rgba(255, 255, 255, 0.08);
            border: 1px solid rgba(255, 255, 255, 0.12);
            display: flex; align-items: center; justify-content: center;
            color: #ffffff;
        }
        .zuno-modal-icon svg { width: 20px; height: 20px; }
        .zuno-modal-title {
            font-size: 17px; font-weight: 700; letter-spacing: -0.01em; margin: 0 0 5px 0;
        }
        .zuno-modal-desc {
            font-size: 13px; line-height: 1.5; color: rgba(255, 255, 255, 0.65); margin: 0;
        }

        .zuno-check-row {
            display: flex; align-items: flex-start; gap: 10px;
            padding: 12px 14px;
            border-radius: 13px;
            background: rgba(255, 255, 255, 0.045);
            border: 1px solid rgba(255, 255, 255, 0.08);
            cursor: pointer;
            margin-bottom: 18px;
            transition: background 0.16s ease, border-color 0.16s ease;
        }
        .zuno-check-row:hover {
            background: rgba(255, 255, 255, 0.07);
            border-color: rgba(255, 255, 255, 0.15);
        }
        .zuno-check-row input {
            accent-color: #ffffff;
            width: 16px; height: 16px; margin: 2px 0 0 0; cursor: pointer;
        }
        .zuno-check-label { font-size: 13px; font-weight: 600; color: #fff; display: block; }
        .zuno-check-sub { font-size: 11.5px; color: rgba(255, 255, 255, 0.5); display: block; margin-top: 2px; }

        .zuno-modal-actions {
            display: flex; align-items: center; justify-content: flex-end; gap: 8px;
        }
        .zuno-mbtn {
            all: unset;
            padding: 9px 15px; border-radius: 11px;
            font-size: 12.5px; font-weight: 600; cursor: pointer;
            transition: transform 0.14s ease, background 0.18s ease, border-color 0.18s ease;
            display: inline-flex; align-items: center; justify-content: center; gap: 6px;
        }
        .zuno-mbtn:active { transform: scale(0.95); }
        .zuno-mbtn.ghost {
            background: rgba(255, 255, 255, 0.07); color: rgba(255, 255, 255, 0.78);
            margin-right: auto;
        }
        .zuno-mbtn.ghost:hover { background: rgba(255, 255, 255, 0.13); color: #fff; }
        .zuno-mbtn.danger-soft {
            background: rgba(239, 68, 68, 0.14);
            border: 1px solid rgba(239, 68, 68, 0.32);
            color: #fca5a5;
        }
        .zuno-mbtn.danger-soft:hover {
            background: rgba(239, 68, 68, 0.85);
            border-color: rgba(239, 68, 68, 0.9);
            color: #ffffff;
        }
        .zuno-mbtn.primary {
            background: #ffffff; color: #09090b;
            box-shadow: 0 4px 16px rgba(255, 255, 255, 0.18);
        }
        .zuno-mbtn.primary:hover { background: rgba(255, 255, 255, 0.88); }

        /* Settings Modal Extras */
        .zuno-set-section { margin-bottom: 18px; }
        .zuno-set-label {
            font-size: 11px; font-weight: 700; text-transform: uppercase;
            letter-spacing: 0.08em; color: rgba(255, 255, 255, 0.45);
            margin-bottom: 8px;
        }
        .zuno-seg {
            display: grid; grid-template-columns: repeat(3, 1fr); gap: 4px;
            padding: 4px; border-radius: 12px;
            background: rgba(255, 255, 255, 0.06);
            border: 1px solid rgba(255, 255, 255, 0.08);
        }
        .zuno-seg-btn {
            all: unset; text-align: center; padding: 8px 6px; border-radius: 9px;
            font-size: 12px; font-weight: 600; color: rgba(255, 255, 255, 0.65);
            cursor: pointer; transition: all 0.16s ease;
        }
        .zuno-seg-btn:hover { color: #fff; }
        .zuno-seg-btn.active {
            background: #ffffff; color: #09090b;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.35);
        }
        .zuno-set-card {
            padding: 12px 14px; border-radius: 13px;
            background: rgba(255, 255, 255, 0.045);
            border: 1px solid rgba(255, 255, 255, 0.08);
            display: flex; align-items: center; justify-content: space-between; gap: 12px;
        }
        .zuno-set-ver { font-size: 13px; font-weight: 600; color: #fff; }
        .zuno-set-status { font-size: 11.5px; color: rgba(255, 255, 255, 0.55); margin-top: 2px; }
        .zuno-input {
            width: 100%; box-sizing: border-box; margin-top: 8px;
            padding: 8px 11px; border-radius: 10px;
            background: rgba(0, 0, 0, 0.45);
            border: 1px solid rgba(255, 255, 255, 0.12);
            color: #fff; font-size: 12px; outline: none;
            font-family: ui-monospace, SFMono-Regular, Consolas, monospace;
        }
        .zuno-input:focus { border-color: rgba(255, 255, 255, 0.4); }

        /* Update Toast */
        #zuno-update-toast {
            position: fixed; bottom: 20px; right: 20px;
            width: 356px; max-width: calc(100vw - 32px);
            background: rgba(14, 14, 17, 0.94);
            backdrop-filter: blur(26px) saturate(160%);
            -webkit-backdrop-filter: blur(26px) saturate(160%);
            border: 1px solid rgba(255, 255, 255, 0.15);
            border-radius: 18px; padding: 17px; color: #ffffff;
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Inter, sans-serif;
            box-shadow: 0 20px 50px rgba(0, 0, 0, 0.78);
            z-index: 2147483646;
            transform: translateY(18px); opacity: 0;
            transition: transform 280ms cubic-bezier(0.16, 1, 0.3, 1), opacity 240ms ease;
        }
        #zuno-update-toast.show { transform: translateY(0); opacity: 1; }
        .zuno-upd-head { display: flex; align-items: center; justify-content: space-between; gap: 10px; margin-bottom: 6px; }
        .zuno-upd-badge {
            font-size: 10.5px; font-weight: 700; letter-spacing: 0.08em; text-transform: uppercase;
            padding: 3px 9px; border-radius: 999px;
            background: rgba(34, 197, 94, 0.18); border: 1px solid rgba(34, 197, 94, 0.35); color: #86efac;
        }
        .zuno-upd-ver { font-size: 12px; color: rgba(255, 255, 255, 0.6); font-variant-numeric: tabular-nums; }
        .zuno-upd-title { font-size: 15px; font-weight: 700; margin: 4px 0; }
        .zuno-upd-notes {
            font-size: 12px; color: rgba(255, 255, 255, 0.68); line-height: 1.48;
            margin-bottom: 12px; max-height: 76px; overflow-y: auto; white-space: pre-line;
        }
        .zuno-upd-bar-wrap {
            width: 100%; height: 4px; border-radius: 999px;
            background: rgba(255, 255, 255, 0.12); overflow: hidden;
            margin-bottom: 8px; display: none;
        }
        .zuno-upd-bar-wrap.active { display: block; }
        .zuno-upd-bar {
            height: 100%; width: 0%; background: #ffffff; border-radius: 999px;
            box-shadow: 0 0 12px rgba(255, 255, 255, 0.65); transition: width 180ms ease;
        }
        .zuno-upd-status { font-size: 11px; color: rgba(255, 255, 255, 0.6); margin-bottom: 10px; min-height: 14px; }
        .zuno-upd-actions { display: flex; gap: 7px; justify-content: flex-end; }
        .zuno-upd-btn {
            all: unset; padding: 7px 12px; border-radius: 10px;
            font-size: 12px; font-weight: 600; cursor: pointer;
            transition: transform 0.14s ease, background 0.18s ease, opacity 0.18s ease;
        }
        .zuno-upd-btn:active { transform: scale(0.94); }
        .zuno-upd-btn.ghost { background: rgba(255, 255, 255, 0.08); color: rgba(255, 255, 255, 0.78); }
        .zuno-upd-btn.ghost:hover { background: rgba(255, 255, 255, 0.15); color: #fff; }
        .zuno-upd-btn.subtle { color: rgba(255, 255, 255, 0.5); margin-right: auto; padding-left: 6px; padding-right: 6px; }
        .zuno-upd-btn.subtle:hover { color: rgba(255, 255, 255, 0.85); }
        .zuno-upd-btn.primary { background: #ffffff; color: #000000; }
        .zuno-upd-btn.primary:hover { background: rgba(255, 255, 255, 0.88); }
        .zuno-upd-btn:disabled { opacity: 0.45; cursor: default; }

        /* Offline Overlay */
        #zuno-offline {
            position: fixed; inset: 0; background: #000000; color: #fff;
            display: none; flex-direction: column; align-items: center; justify-content: center;
            z-index: 2147483642;
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Inter, sans-serif; gap: 14px;
        }
        #zuno-offline svg { width: 58px; height: 58px; stroke: rgba(255,255,255,0.45); }
        .offline-text { font-size: 20px; font-weight: 700; letter-spacing: 0.02em; }
        .offline-sub { font-size: 13px; color: rgba(255,255,255,0.55); }
        .offline-retry {
            all: unset; margin-top: 6px; padding: 9px 18px; border-radius: 11px;
            background: #ffffff; color: #000; font-size: 13px; font-weight: 600; cursor: pointer;
        }
        .offline-retry:hover { background: rgba(255,255,255,0.88); }

        /* Mini Status Toast */
        #zuno-mini-toast {
            position: fixed; top: 60px; right: 16px;
            padding: 9px 14px; border-radius: 12px;
            background: rgba(18, 18, 21, 0.92);
            border: 1px solid rgba(255, 255, 255, 0.14);
            color: #fff; font-size: 12px; font-weight: 500;
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Inter, sans-serif;
            box-shadow: 0 12px 32px rgba(0,0,0,0.6);
            z-index: 2147483646;
            opacity: 0; transform: translateY(-6px);
            pointer-events: none;
            transition: opacity 200ms ease, transform 200ms ease;
        }
        #zuno-mini-toast.show { opacity: 1; transform: translateY(0); }
    `;

    const style = document.createElement('style');
    style.id = 'zuno-shell-css';
    style.textContent = css;
    (document.head || document.documentElement).appendChild(style);

    // Drag bar & 8 native resize edges
    const drag = document.createElement('div');
    drag.id = 'zuno-drag-region';
    document.documentElement.appendChild(drag);
    drag.addEventListener('mousedown', (e) => {
        if (e.button !== 0) return;
        if (e.detail === 2) { post({ cmd: 'toggle_maximize' }); return; }
        post({ cmd: 'start_drag' });
    });

    for (const edge of ['n', 's', 'w', 'e', 'nw', 'ne', 'sw', 'se']) {
        const el = document.createElement('div');
        el.className = `zuno-edge zuno-edge-${edge}`;
        el.addEventListener('mousedown', (e) => {
            if (e.button !== 0) return;
            e.preventDefault();
            e.stopPropagation();
            post({ cmd: 'resize_edge', edge });
        });
        document.documentElement.appendChild(el);
    }

    // Toolbar
    const toolbar = document.createElement('div');
    toolbar.id = 'zuno-toolbar';
    toolbar.innerHTML = `
        <button class="zuno-btn" id="zuno-back" title="Back"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="15 18 9 12 15 6"/></svg></button>
        <button class="zuno-btn" id="zuno-fwd" title="Forward"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg></button>
        <button class="zuno-btn" id="zuno-refresh" title="Refresh"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="23 4 23 10 17 10"/><path d="M20.49 15a9 9 0 1 1-2.12-9.36L23 10"/></svg></button>
        <div class="zuno-divider"></div>
        <button class="zuno-btn" id="zuno-pip" title="Picture in Picture">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <rect x="2.5" y="4" width="19" height="16" rx="2.5"/>
                <rect x="11.5" y="11" width="7.5" height="6.5" rx="1.2" fill="currentColor" stroke="none" opacity="0.92"/>
            </svg>
        </button>
        <button class="zuno-btn" id="zuno-settings-btn" title="Preferences & Updates">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <circle cx="12" cy="12" r="3"/>
                <path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09a1.65 1.65 0 0 0-1-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09a1.65 1.65 0 0 0 1.51-1 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1z"/>
            </svg>
        </button>
        <div class="zuno-divider"></div>
        <button class="zuno-btn" id="zuno-min" title="Minimize"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"><line x1="5" y1="12" x2="19" y2="12"/></svg></button>
        <button class="zuno-btn" id="zuno-max" title="Maximize / Restore"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><rect x="3.5" y="3.5" width="17" height="17" rx="2.2"/></svg></button>
        <button class="zuno-btn danger" id="zuno-close" title="Close"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg></button>
    `;
    document.documentElement.appendChild(toolbar);

    const $ = (id) => document.getElementById(id);
    const prevent = (fn) => (e) => { e.preventDefault(); e.stopPropagation(); fn(); };

    $('zuno-min').addEventListener('click', prevent(() => post({ cmd: 'minimize' })));
    $('zuno-max').addEventListener('click', prevent(() => post({ cmd: 'toggle_maximize' })));
    $('zuno-close').addEventListener('click', prevent(() => post({ cmd: 'request_close' })));

    if (!IS_SPLASH) {
        $('zuno-back').addEventListener('click', prevent(() => history.back()));
        $('zuno-fwd').addEventListener('click', prevent(() => history.forward()));
        $('zuno-refresh').addEventListener('click', prevent(() => {
            const b = $('zuno-refresh');
            b.classList.remove('spin'); void b.offsetWidth; b.classList.add('spin');
            setTimeout(() => location.reload(), 120);
        }));
    }

    function findBestVideo() {
        const collect = (doc) => { try { return Array.from(doc.querySelectorAll('video')); } catch (_) { return []; } };
        let videos = collect(document);
        if (!videos.length) {
            for (const f of Array.from(document.querySelectorAll('iframe'))) {
                try { if (f.contentDocument) videos = videos.concat(collect(f.contentDocument)); } catch (_) {}
            }
        }
        if (!videos.length) return null;
        return videos.find(v => !v.paused && !v.ended && v.readyState >= 2)
            || videos.find(v => v.readyState >= 2)
            || videos[0];
    }

    const pipBtn = $('zuno-pip');
    pipBtn.addEventListener('click', prevent(async () => {
        if (IS_SPLASH) return;
        try {
            if (document.pictureInPictureElement) {
                await document.exitPictureInPicture();
                pipBtn.classList.remove('active');
                return;
            }
            const video = findBestVideo();
            if (!video) return;
            if (video.disablePictureInPicture) video.disablePictureInPicture = false;
            await video.requestPictureInPicture();
            pipBtn.classList.add('active');
        } catch (_) {}
    }));
    document.addEventListener('enterpictureinpicture', () => pipBtn.classList.add('active'));
    document.addEventListener('leavepictureinpicture', () => pipBtn.classList.remove('active'));

    if (IS_SPLASH) {
        $('zuno-settings-btn').addEventListener('click', prevent(() => {}));
        return;
    }

    // Mini toast helper
    const miniToast = document.createElement('div');
    miniToast.id = 'zuno-mini-toast';
    document.documentElement.appendChild(miniToast);
    let toastTimer = null;
    window.__zunoMiniToast = function (msg) {
        miniToast.textContent = msg;
        miniToast.classList.add('show');
        clearTimeout(toastTimer);
        toastTimer = setTimeout(() => miniToast.classList.remove('show'), 2400);
    };

    // Offline overlay
    const offDiv = document.createElement('div');
    offDiv.id = 'zuno-offline';
    offDiv.innerHTML = `
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <line x1="1" y1="1" x2="23" y2="23"></line>
            <path d="M16.72 11.06A10.94 10.94 0 0 1 19 12.55"></path>
            <path d="M5 12.55a10.94 10.94 0 0 1 5.17-2.39"></path>
            <path d="M10.71 5.05A16 16 0 0 1 22.58 9"></path>
            <path d="M1.42 9a15.91 15.91 0 0 1 4.7-2.88"></path>
            <path d="M8.53 16.11a6 6 0 0 1 6.95 0"></path>
            <line x1="12" y1="20" x2="12.01" y2="20"></line>
        </svg>
        <div class="offline-text">Connection Lost</div>
        <div class="offline-sub">Waiting for network to reconnect...</div>
        <button class="offline-retry" id="zuno-offline-retry">Retry Now</button>
    `;
    document.documentElement.appendChild(offDiv);
    const isErrPage = () => location.protocol === 'chrome-error:' || !navigator.onLine;
    const syncOff = () => { offDiv.style.display = isErrPage() ? 'flex' : 'none'; };
    $('zuno-offline-retry').addEventListener('click', () => location.replace(ZUNO_URL));
    window.addEventListener('offline', syncOff);
    window.addEventListener('online', () => {
        offDiv.style.display = 'none';
        if (location.protocol === 'chrome-error:') location.replace(ZUNO_URL);
    });
    syncOff();

    // Close Confirmation Modal
    const closeBackdrop = document.createElement('div');
    closeBackdrop.id = 'zuno-close-modal';
    closeBackdrop.className = 'zuno-modal-backdrop';
    closeBackdrop.innerHTML = `
        <div class="zuno-modal" role="dialog" aria-modal="true" aria-labelledby="zuno-cm-title">
            <div class="zuno-modal-top">
                <div class="zuno-modal-icon">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <rect x="2" y="3" width="20" height="14" rx="2"/>
                        <path d="M8 21h8"/>
                        <path d="M12 17v4"/>
                    </svg>
                </div>
                <div>
                    <h3 class="zuno-modal-title" id="zuno-cm-title">Keep Zuno in the system tray?</h3>
                    <p class="zuno-modal-desc">Zuno can stay running quietly in your system tray for instant reopening and background playback, or exit completely.</p>
                </div>
            </div>
            <label class="zuno-check-row">
                <input type="checkbox" id="zuno-cm-remember"/>
                <div>
                    <span class="zuno-check-label">Remember my choice (don't ask again)</span>
                    <span class="zuno-check-sub">Leave unchecked to always ask. You can change this anytime in Preferences or the tray menu.</span>
                </div>
            </label>
            <div class="zuno-modal-actions">
                <button class="zuno-mbtn ghost" id="zuno-cm-cancel">Cancel</button>
                <button class="zuno-mbtn danger-soft" id="zuno-cm-quit">Quit Zuno</button>
                <button class="zuno-mbtn primary" id="zuno-cm-tray">Minimize to Tray</button>
            </div>
        </div>
    `;
    document.documentElement.appendChild(closeBackdrop);

    function openBackdrop(el) {
        el.classList.add('open');
        requestAnimationFrame(() => el.classList.add('visible'));
    }
    function closeBackdropModal(el) {
        el.classList.remove('visible');
        setTimeout(() => el.classList.remove('open'), 220);
    }

    window.__zunoShowCloseModal = function () {
        const cb = $('zuno-cm-remember');
        if (cb) cb.checked = false;
        openBackdrop(closeBackdrop);
    };

    closeBackdrop.addEventListener('click', (e) => {
        if (e.target === closeBackdrop) closeBackdropModal(closeBackdrop);
    });
    $('zuno-cm-cancel').addEventListener('click', () => closeBackdropModal(closeBackdrop));
    $('zuno-cm-tray').addEventListener('click', () => {
        const remember = !!$('zuno-cm-remember').checked;
        closeBackdropModal(closeBackdrop);
        post({ cmd: 'close_decision', action: 'tray', remember });
    });
    $('zuno-cm-quit').addEventListener('click', () => {
        const remember = !!$('zuno-cm-remember').checked;
        closeBackdropModal(closeBackdrop);
        post({ cmd: 'close_decision', action: 'quit', remember });
    });

    // Settings / Preferences Modal
    let currentSettings = { closeBehavior: 'Ask', updateUrlOverride: '' };
    const setBackdrop = document.createElement('div');
    setBackdrop.id = 'zuno-settings-modal';
    setBackdrop.className = 'zuno-modal-backdrop';
    setBackdrop.innerHTML = `
        <div class="zuno-modal" role="dialog" aria-modal="true" aria-labelledby="zuno-sm-title">
            <div class="zuno-modal-top">
                <div class="zuno-modal-icon">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <circle cx="12" cy="12" r="3"/>
                        <path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09a1.65 1.65 0 0 0-1-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09a1.65 1.65 0 0 0 1.51-1 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1z"/>
                    </svg>
                </div>
                <div>
                    <h3 class="zuno-modal-title" id="zuno-sm-title">Zuno Preferences</h3>
                    <p class="zuno-modal-desc">Control close behavior, system tray persistence, and app updates.</p>
                </div>
            </div>

            <div class="zuno-set-section">
                <div class="zuno-set-label">When clicking Close (×)</div>
                <div class="zuno-seg" id="zuno-seg-close">
                    <button class="zuno-seg-btn" data-val="Ask">Always Ask</button>
                    <button class="zuno-seg-btn" data-val="Tray">System Tray</button>
                    <button class="zuno-seg-btn" data-val="Quit">Quit App</button>
                </div>
            </div>

            <div class="zuno-set-section">
                <div class="zuno-set-label">Desktop Updates</div>
                <div class="zuno-set-card">
                    <div>
                        <div class="zuno-set-ver">Zuno Desktop v${APP_VERSION}</div>
                        <div class="zuno-set-status" id="zuno-set-upd-status">Automatic update checks enabled</div>
                    </div>
                    <button class="zuno-mbtn primary" id="zuno-set-check-upd">Check Now</button>
                </div>
                <input class="zuno-input" id="zuno-set-upd-url" type="text" placeholder="GitHub repo URL (https://github.com/user/zuno-desktop) or manifest URL"/>
            </div>

            <div class="zuno-modal-actions">
                <button class="zuno-mbtn ghost" id="zuno-sm-reload">Reload Zuno</button>
                <button class="zuno-mbtn primary" id="zuno-sm-done">Done</button>
            </div>
        </div>
    `;
    document.documentElement.appendChild(setBackdrop);

    function paintCloseSeg(val) {
        for (const btn of setBackdrop.querySelectorAll('.zuno-seg-btn')) {
            btn.classList.toggle('active', btn.dataset.val === val);
        }
    }

    window.__zunoSyncSettings = function (data) {
        if (!data) return;
        currentSettings = data;
        paintCloseSeg(data.closeBehavior || 'Ask');
        const inp = $('zuno-set-upd-url');
        if (inp && typeof data.updateUrlOverride === 'string') {
            inp.value = data.updateUrlOverride;
        }
    };

    window.__zunoSetUpdateCheckStatus = function (msg) {
        const el = $('zuno-set-upd-status');
        if (el) el.textContent = msg;
    };

    window.__zunoOpenSettings = function () {
        post({ cmd: 'get_settings' });
        openBackdrop(setBackdrop);
    };

    $('zuno-settings-btn').addEventListener('click', prevent(() => window.__zunoOpenSettings()));
    setBackdrop.addEventListener('click', (e) => {
        if (e.target === setBackdrop) {
            post({ cmd: 'save_update_url', url: $('zuno-set-upd-url').value || '' });
            closeBackdropModal(setBackdrop);
        }
    });
    $('zuno-sm-done').addEventListener('click', () => {
        post({ cmd: 'save_update_url', url: $('zuno-set-upd-url').value || '' });
        closeBackdropModal(setBackdrop);
    });
    $('zuno-sm-reload').addEventListener('click', () => {
        closeBackdropModal(setBackdrop);
        location.reload();
    });
    for (const btn of setBackdrop.querySelectorAll('.zuno-seg-btn')) {
        btn.addEventListener('click', () => {
            const val = btn.dataset.val;
            paintCloseSeg(val);
            post({ cmd: 'set_close_behavior', value: val });
        });
    }
    $('zuno-set-check-upd').addEventListener('click', () => {
        post({ cmd: 'save_update_url', url: $('zuno-set-upd-url').value || '' });
        window.__zunoSetUpdateCheckStatus('Checking for updates...');
        post({ cmd: 'check_updates' });
    });

    window.addEventListener('keydown', (e) => {
        if (e.key === 'Escape') {
            if (closeBackdrop.classList.contains('open')) closeBackdropModal(closeBackdrop);
            if (setBackdrop.classList.contains('open')) closeBackdropModal(setBackdrop);
        }
    });

    // Update Toast
    let latestUpdateInfo = null;
    window.__zunoShowUpdate = function (info) {
        if (!info || !info.version) return;
        latestUpdateInfo = info;
        $('zuno-settings-btn')?.classList.add('has-badge');

        let toast = document.getElementById('zuno-update-toast');
        if (!toast) {
            toast = document.createElement('div');
            toast.id = 'zuno-update-toast';
            toast.innerHTML = `
                <div class="zuno-upd-head">
                    <span class="zuno-upd-badge">Update Available</span>
                    <span class="zuno-upd-ver" id="zuno-upd-ver"></span>
                </div>
                <div class="zuno-upd-title">New version of Zuno ready</div>
                <div class="zuno-upd-notes" id="zuno-upd-notes"></div>
                <div class="zuno-upd-bar-wrap" id="zuno-upd-bar-wrap">
                    <div class="zuno-upd-bar" id="zuno-upd-bar"></div>
                </div>
                <div class="zuno-upd-status" id="zuno-upd-status"></div>
                <div class="zuno-upd-actions">
                    <button class="zuno-upd-btn subtle" id="zuno-upd-skip">Skip</button>
                    <button class="zuno-upd-btn ghost" id="zuno-upd-later">Later</button>
                    <button class="zuno-upd-btn primary" id="zuno-upd-install">Install & Restart</button>
                </div>
            `;
            document.documentElement.appendChild(toast);

            $('zuno-upd-later').addEventListener('click', () => {
                toast.classList.remove('show');
                setTimeout(() => toast.remove(), 260);
            });
            $('zuno-upd-skip').addEventListener('click', () => {
                if (latestUpdateInfo?.version) {
                    post({ cmd: 'skip_update', version: latestUpdateInfo.version });
                }
                $('zuno-settings-btn')?.classList.remove('has-badge');
                toast.classList.remove('show');
                setTimeout(() => toast.remove(), 260);
            });
            $('zuno-upd-install').addEventListener('click', () => {
                $('zuno-upd-install').disabled = true;
                $('zuno-upd-later').disabled = true;
                $('zuno-upd-skip').disabled = true;
                $('zuno-upd-bar-wrap').classList.add('active');
                $('zuno-upd-bar').style.width = '8%';
                $('zuno-upd-status').textContent = 'Starting download...';
                post({ cmd: 'install_update' });
            });
        }

        $('zuno-upd-ver').textContent = 'v' + info.version;
        $('zuno-upd-notes').textContent = info.notes || 'Performance improvements and bug fixes.';
        requestAnimationFrame(() => toast.classList.add('show'));
    };

    window.__zunoUpdateProgress = function (pct, text, failed) {
        const bar = $('zuno-upd-bar');
        const status = $('zuno-upd-status');
        if (bar) bar.style.width = Math.max(0, Math.min(100, pct)) + '%';
        if (status && text) status.textContent = text;
        if (failed) {
            if ($('zuno-upd-install')) $('zuno-upd-install').disabled = false;
            if ($('zuno-upd-later')) $('zuno-upd-later').disabled = false;
            if ($('zuno-upd-skip')) $('zuno-upd-skip').disabled = false;
        }
    };

    post({ cmd: 'get_settings' });
})();
""";
    }
}
