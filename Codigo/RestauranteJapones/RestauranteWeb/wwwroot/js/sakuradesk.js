// SakuraDesk - busca instantanea nas listagens.
// Uso: <input data-sd-filter="#idDoContainer"> e, em cada item filtravel, o atributo data-sd-item.
(function () {
  function normalizar(texto) {
    return (texto || "").toLowerCase().normalize("NFD").replace(/[̀-ͯ]/g, "");
  }

  document.querySelectorAll("[data-sd-filter]").forEach(function (campo) {
    var alvo = document.querySelector(campo.getAttribute("data-sd-filter"));
    if (!alvo) { return; }
    var cartao = campo.closest(".sd-list-card");
    var vazio = cartao ? cartao.querySelector("[data-sd-noresult]") : null;
    var contador = cartao ? cartao.querySelector("[data-sd-visible]") : null;

    campo.addEventListener("input", function () {
      var termo = normalizar(campo.value.trim());
      var visiveis = 0;
      alvo.querySelectorAll("[data-sd-item]").forEach(function (item) {
        var mostrar = !termo || normalizar(item.textContent).indexOf(termo) !== -1;
        item.classList.toggle("d-none", !mostrar);
        if (mostrar) { visiveis++; }
      });
      if (vazio) { vazio.classList.toggle("d-none", visiveis !== 0); }
      if (contador) { contador.textContent = visiveis; }
    });
  });

  document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) {
    if (window.bootstrap) { new bootstrap.Tooltip(el); }
  });
})();
