/* ==========================================================================
   Dalelk — site.js | Progressive UX enhancements (no business logic)
   ========================================================================== */
(function () {
  "use strict";

  document.addEventListener("DOMContentLoaded", function () {
    initMobileNav();
    initSidebar();
    initConfirmDialogs();
    initImagePreview();
    initAutoDismissAlerts();
  });

  /* ---------- Mobile navbar ---------- */
  function initMobileNav() {
    var toggle = document.querySelector("[data-nav-toggle]");
    var collapse = document.querySelector("[data-nav-collapse]");
    if (!toggle || !collapse) return;

    toggle.addEventListener("click", function () {
      var open = collapse.classList.toggle("open");
      toggle.setAttribute("aria-expanded", open ? "true" : "false");
    });
  }

  /* ---------- Admin sidebar ---------- */
  function initSidebar() {
    var toggle = document.querySelector("[data-sidebar-toggle]");
    var sidebar = document.querySelector("[data-sidebar]");
    var backdrop = document.querySelector("[data-sidebar-backdrop]");
    if (!toggle || !sidebar) return;

    var close = function () {
      sidebar.classList.remove("open");
      if (backdrop) backdrop.classList.remove("show");
    };

    toggle.addEventListener("click", function () {
      var open = sidebar.classList.toggle("open");
      if (backdrop) backdrop.classList.toggle("show", open);
    });

    if (backdrop) {
      backdrop.addEventListener("click", close);
    }

    // Close the sidebar when a link inside it is clicked (mobile)
    var links = sidebar.querySelectorAll("a");
    for (var i = 0; i < links.length; i++) {
      links[i].addEventListener("click", function () {
        if (window.innerWidth <= 991) close();
      });
    }
  }

  /* ---------- Confirm dialogs for destructive/action forms ---------- */
  function initConfirmDialogs() {
    var forms = document.querySelectorAll("form[data-confirm]");
    for (var i = 0; i < forms.length; i++) {
      (function (form) {
        form.addEventListener("submit", function (e) {
          var message = form.getAttribute("data-confirm") || "هل أنت متأكد؟";
          if (!window.confirm(message)) {
            e.preventDefault();
          }
        });
      })(forms[i]);
    }
  }

  /* ---------- Image preview for file inputs ---------- */
  function initImagePreview() {
    var inputs = document.querySelectorAll("input[type='file'][data-preview-target]");
    for (var i = 0; i < inputs.length; i++) {
      (function (input) {
        input.addEventListener("change", function () {
          var target = document.querySelector(input.getAttribute("data-preview-target"));
          if (!target || !input.files || !input.files[0]) return;
          var file = input.files[0];
          if (!file.type.startsWith("image/")) return;
          var reader = new FileReader();
          reader.onload = function (e) {
            var img = target;
            if (target.tagName.toLowerCase() !== "img") {
              img = target.querySelector("img") || document.createElement("img");
              target.innerHTML = "";
              target.appendChild(img);
            }
            img.src = e.target.result;
            img.alt = "معاينة الصورة";
            target.style.display = "";
          };
          reader.readAsDataURL(file);
        });
      })(inputs[i]);
    }
  }

  /* ---------- Auto-dismiss alerts ---------- */
  function initAutoDismissAlerts() {
    var alerts = document.querySelectorAll("[data-auto-dismiss]");
    for (var i = 0; i < alerts.length; i++) {
      (function (alertEl) {
        var timeout = parseInt(alertEl.getAttribute("data-auto-dismiss"), 10) || 6000;
        setTimeout(function () {
          var parent = alertEl.parentNode;
          if (alertEl.parentNode) {
            alertEl.style.transition = "opacity .4s ease";
            alertEl.style.opacity = "0";
            setTimeout(function () {
              if (alertEl.parentNode) alertEl.parentNode.removeChild(alertEl);
            }, 400);
          }
        }, timeout);
      })(alerts[i]);
    }
  }
})();
