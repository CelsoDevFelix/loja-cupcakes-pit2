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

    if (nome.trim() == "" || email.trim() == "") {
        alert("Preencha nome e email.");
        return false;
    }
    return true;
}
