function avisarCarrinho(nome) {
    alert(nome + " adicionado ao carrinho!");
    return true;
}

function confirmarRemocao() {
    return confirm("Tem certeza que deseja remover este item?");
}

function validarCadastro() {
    var nome = document.getElementById("nome").value;
    var email = document.getElementById("email").value;
    var cep = document.getElementById("cep").value.replace(/\D/g, "");

    if (nome.trim() == "" || email.trim() == "") {
        alert("Preencha nome e email.");
        return false;
    }
    if (cep.length != 8) {
        alert("Informe um CEP valido com 8 numeros.");
        return false;
    }
    return true;
}
