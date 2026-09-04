const produtosContainer = document.querySelector("#lista-produtos");
const clientesContainer = document.querySelector("#lista-clientes");
const comprasContainer = document.querySelector("#lista-compras");

const modal = document.querySelector("#modal-produto");
const form = document.querySelector("#form-produto");
const modalTitulo = document.querySelector("#modal-titulo");

const modalCliente = document.querySelector("#modal-cliente");
const formCliente = document.querySelector("#form-cliente");
const modalClienteTitulo = document.querySelector("#modal-cliente-titulo");

const modalCompra = document.querySelector("#modal-compra");
const formCompra = document.querySelector("#form-compra");

const produtoId = document.querySelector("#produto-id");
const produtoNome = document.querySelector("#produto-nome");
const produtoDescricao = document.querySelector("#produto-descricao");
const produtoPreco = document.querySelector("#produto-preco");
const produtoEstoque = document.querySelector("#produto-estoque");

const clienteId = document.querySelector("#cliente-id");
const clienteNome = document.querySelector("#cliente-nome");
const clienteCep = document.querySelector("#cliente-cep");
const clienteRua = document.querySelector("#cliente-rua");
const clienteNumero = document.querySelector("#cliente-numero");
const clienteTelefone = document.querySelector("#cliente-telefone");
const clienteEmail = document.querySelector("#cliente-email");

const compraProdutoId = document.querySelector("#compra-produto-id");
const compraProdutoNome = document.querySelector("#compra-produto-nome");
const compraProdutoPreco = document.querySelector("#compra-produto-preco");
const compraCliente = document.querySelector("#compra-cliente");
const compraFuncionario = document.querySelector("#compra-funcionario");
const compraData = document.querySelector("#compra-data");

const resultadoRelatorio = document.querySelector("#resultado-relatorio");

const btnNovoProduto = document.querySelector("#btn-novo-produto");
const btnFecharModal = document.querySelector("#btn-fechar-modal");
const btnCancelar = document.querySelector("#btn-cancelar");

const btnNovoCliente = document.querySelector("#btn-novo-cliente");
const btnFecharModalCliente = document.querySelector("#btn-fechar-modal-cliente");
const btnCancelarCliente = document.querySelector("#btn-cancelar-cliente");

const btnFecharModalCompra = document.querySelector("#btn-fechar-modal-compra");
const btnCancelarCompra = document.querySelector("#btn-cancelar-compra");


/* Formatting */

function formatarPreco(preco) {
    return Number(preco ?? 0).toLocaleString("pt-BR", {
        style: "currency",
        currency: "BRL"
    });
}

function formatarData(data) {
    if (!data)
        return "-";

    const dataFormatada = new Date(data);

    if (Number.isNaN(dataFormatada.getTime()))
        return data;

    return dataFormatada.toLocaleDateString("pt-BR");
}

function formatarNomeColuna(coluna) {
    return coluna
        .replace(/([A-Z])/g, " $1")
        .replace(/^./, letra => letra.toUpperCase());
}


/* Products */

async function carregarProdutos() {
    try {
        const resposta = await fetch("/api/produto");

        if (!resposta.ok)
            throw new Error("Não foi possível carregar os produtos.");

        const produtos = await resposta.json();

        renderizarProdutos(produtos);
    } catch (erro) {
        console.error(erro);

        produtosContainer.innerHTML = `
            <p>Não foi possível carregar os produtos.</p>
        `;
    }
}

function renderizarProdutos(produtos) {
    produtosContainer.innerHTML = "";

    if (produtos.length === 0) {
        produtosContainer.innerHTML = `
            <p>Nenhum produto cadastrado.</p>
        `;

        return;
    }

    for (const produto of produtos) {
        const card = document.createElement("article");

        card.classList.add("produto");

        const preco = Number(produto.prodPrecoDeVenda ?? 0);
        const estoque = produto.prodQtd ?? 0;

        let estoqueClasse = "";

        if (estoque === 0)
            estoqueClasse = "estoque-esgotado";
        else if (estoque <= 5)
            estoqueClasse = "estoque-baixo";

        card.innerHTML = `
            <h3>${produto.prodName}</h3>

            <p>
                ${produto.prodDescricao ?? "Sem descrição."}
            </p>

            <strong>
                ${formatarPreco(preco)}
            </strong>

            <span class="${estoqueClasse}">
                Estoque: ${estoque}
            </span>

            <div class="produto-acoes">
                <button
                    class="btn btn-primary"
                    onclick="comprarProduto(${produto.prodId})">
                    Comprar
                </button>

                <button
                    class="btn"
                    onclick="editarProduto(${produto.prodId})">
                    Editar
                </button>

                <button
                    class="btn btn-danger"
                    onclick="excluirProduto(${produto.prodId})">
                    Excluir
                </button>
            </div>
        `;

        produtosContainer.appendChild(card);
    }
}

async function editarProduto(id) {
    try {
        const resposta = await fetch(`/api/produto/${id}`);

        if (!resposta.ok)
            throw new Error("Produto não encontrado.");

        const produto = await resposta.json();

        produtoId.value = produto.prodId;
        produtoNome.value = produto.prodName ?? "";
        produtoDescricao.value = produto.prodDescricao ?? "";
        produtoPreco.value = produto.prodPrecoDeVenda ?? 0;
        produtoEstoque.value = produto.prodQtd ?? 0;

        modalTitulo.textContent = "Editar produto";

        abrirModal();
    } catch (erro) {
        console.error(erro);

        alert(erro.message || "Não foi possível carregar o produto.");
    }
}

async function salvarProduto(event) {
    event.preventDefault();

    const id = produtoId.value;

    const produto = {
        prodId: id ? Number(id) : 0,
        prodName: produtoNome.value,
        prodDescricao: produtoDescricao.value,
        prodPrecoDeVenda: Number(produtoPreco.value),
        prodQtd: Number(produtoEstoque.value)
    };

    try {
        const resposta = await fetch(
            id ? `/api/produto/${id}` : "/api/produto",
            {
                method: id ? "PUT" : "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(produto)
            }
        );

        if (!resposta.ok) {
            const mensagem = await resposta.text();

            throw new Error(
                mensagem || "Não foi possível salvar o produto."
            );
        }

        fecharModal();

        await carregarProdutos();

        alert(
            id
                ? "Produto atualizado com sucesso!"
                : "Produto cadastrado com sucesso!"
        );
    } catch (erro) {
        console.error(erro);

        alert(erro.message || "Não foi possível salvar o produto.");
    }
}

async function excluirProduto(id) {
    const confirmar = confirm(
        "Tem certeza que deseja excluir este produto?"
    );

    if (!confirmar)
        return;

    try {
        const resposta = await fetch(`/api/produto/${id}`, {
            method: "DELETE"
        });

        if (!resposta.ok) {
            const mensagem = await resposta.text();

            throw new Error(
                mensagem || "Não foi possível excluir o produto."
            );
        }

        await carregarProdutos();

        alert("Produto excluído com sucesso!");
    } catch (erro) {
        console.error(erro);

        alert(erro.message || "Não foi possível excluir o produto.");
    }
}


/* Clients */

async function carregarClientes() {
    try {
        const [
            clientesResposta,
            telefonesResposta,
            emailsResposta
        ] = await Promise.all([
            fetch("/api/cliente"),
            fetch("/api/telefone"),
            fetch("/api/email")
        ]);

        if (!clientesResposta.ok)
            throw new Error("Não foi possível carregar os clientes.");

        if (!telefonesResposta.ok)
            throw new Error("Não foi possível carregar os telefones.");

        if (!emailsResposta.ok)
            throw new Error("Não foi possível carregar os e-mails.");

        const clientes = await clientesResposta.json();
        const telefones = await telefonesResposta.json();
        const emails = await emailsResposta.json();

        renderizarClientes(clientes, telefones, emails);
    } catch (erro) {
        console.error(erro);

        clientesContainer.innerHTML = `
            <p>Não foi possível carregar os clientes.</p>
        `;
    }
}

function renderizarClientes(clientes, telefones, emails) {
    clientesContainer.innerHTML = "";

    if (clientes.length === 0) {
        clientesContainer.innerHTML = `
            <p>Nenhum cliente cadastrado.</p>
        `;

        return;
    }

    for (const cliente of clientes) {
        const telefone = telefones.find(
            telefone => telefone.codCliente === cliente.codCliente
        );

        const email = emails.find(
            email => email.codCliente === cliente.codCliente
        );

        const card = document.createElement("article");

        card.classList.add("cliente");

        card.innerHTML = `
            <h3>${cliente.nome}</h3>

            <div class="cliente-info">
                <span>
                    CEP: ${cliente.cep ?? "Não informado"}
                </span>

                <span>
                    Rua: ${cliente.rua ?? "Não informada"}
                </span>

                <span>
                    Número: ${cliente.numeroCasa ?? "Não informado"}
                </span>

                <span>
                    Telefone: ${telefone?.numero ?? "Não informado"}
                </span>

                <span>
                    E-mail: ${email?.emailEndereco ?? "Não informado"}
                </span>
            </div>

            <div class="cliente-acoes">
                <button
                    class="btn"
                    onclick="editarCliente(${cliente.codCliente})">
                    Editar
                </button>

                <button
                    class="btn btn-danger"
                    onclick="excluirCliente(${cliente.codCliente})">
                    Excluir
                </button>
            </div>
        `;

        clientesContainer.appendChild(card);
    }
}

async function editarCliente(id) {
    try {
        const resposta = await fetch(`/api/cliente/${id}`);

        if (!resposta.ok)
            throw new Error("Cliente não encontrado.");

        const cliente = await resposta.json();

        clienteId.value = cliente.codCliente;
        clienteNome.value = cliente.nome ?? "";
        clienteCep.value = cliente.cep ?? "";
        clienteRua.value = cliente.rua ?? "";
        clienteNumero.value = cliente.numeroCasa ?? "";
        clienteTelefone.value = cliente.telefone ?? "";
        clienteEmail.value = cliente.email ?? "";

        modalClienteTitulo.textContent = "Editar cliente";

        abrirModalCliente();
    } catch (erro) {
        console.error(erro);

        alert(erro.message || "Não foi possível carregar o cliente.");
    }
}

async function salvarCliente(event) {
    event.preventDefault();

    const id = clienteId.value;

    const cliente = {
        nome: clienteNome.value,
        cep: Number(clienteCep.value),
        rua: clienteRua.value,
        numeroCasa: Number(clienteNumero.value),
        telefone: clienteTelefone.value,
        email: clienteEmail.value
    };

    try {
        const resposta = await fetch(
            id ? `/api/cliente/${id}` : "/api/cliente",
            {
                method: id ? "PUT" : "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(cliente)
            }
        );

        if (!resposta.ok) {
            const mensagem = await resposta.text();

            throw new Error(
                mensagem || "Não foi possível salvar o cliente."
            );
        }

        fecharModalCliente();

        await carregarClientes();

        alert(
            id
                ? "Cliente atualizado com sucesso!"
                : "Cliente cadastrado com sucesso!"
        );
    } catch (erro) {
        console.error(erro);

        alert(erro.message || "Não foi possível salvar o cliente.");
    }
}

async function excluirCliente(id) {
    const confirmar = confirm(
        "Tem certeza que deseja excluir este cliente?"
    );

    if (!confirmar)
        return;

    try {
        const resposta = await fetch(`/api/cliente/${id}`, {
            method: "DELETE"
        });

        if (!resposta.ok) {
            const mensagem = await resposta.text();

            throw new Error(
                mensagem || "Não foi possível excluir o cliente."
            );
        }

        await carregarClientes();

        alert("Cliente excluído com sucesso!");
    } catch (erro) {
        console.error(erro);

        alert(erro.message || "Não foi possível excluir o cliente.");
    }
}


/* Modals */

function abrirModal() {
    modal.classList.remove("hidden");
}

function fecharModal() {
    modal.classList.add("hidden");
    form.reset();
    produtoId.value = "";
}

function abrirModalCliente() {
    modalCliente.classList.remove("hidden");
}

function fecharModalCliente() {
    modalCliente.classList.add("hidden");
    formCliente.reset();
    clienteId.value = "";
}

function novoProduto() {
    modalTitulo.textContent = "Novo produto";

    form.reset();
    produtoId.value = "";

    abrirModal();
}

function novoCliente() {
    modalClienteTitulo.textContent = "Novo cliente";

    formCliente.reset();
    clienteId.value = "";

    abrirModalCliente();
}


/* Purchases */

async function carregarCompras() {
    try {
        const resposta = await fetch("/api/compra");

        if (!resposta.ok)
            throw new Error("Não foi possível carregar as compras.");

        const compras = await resposta.json();

        comprasContainer.innerHTML = "";

        if (compras.length === 0) {
            comprasContainer.innerHTML = `
                <p>Nenhuma compra realizada.</p>
            `;

            return;
        }

        for (const compra of compras) {
            const card = document.createElement("article");

            card.classList.add("compra");

            const preco = Number(
                compra.produto?.prodPrecoDeVenda ?? 0
            );

            card.innerHTML = `
                <h3>
                    ${compra.produto?.prodName ?? "Produto não encontrado"}
                </h3>

                <div class="compra-info">
                    <span>
                        Cliente:
                        ${compra.cliente?.nome ?? "Não informado"}
                    </span>

                    <span>
                        Data:
                        ${formatarData(compra.copDataCompra)}
                    </span>

                    <strong>
                        ${formatarPreco(preco)}
                    </strong>
                </div>
            `;

            comprasContainer.appendChild(card);
        }
    } catch (erro) {
        console.error(erro);

        comprasContainer.innerHTML = `
            <p>Não foi possível carregar as compras.</p>
        `;
    }
}

async function comprarProduto(id) {
    try {
        const [
            produtoResposta,
            clientesResposta,
            funcionariosResposta
        ] = await Promise.all([
            fetch(`/api/produto/${id}`),
            fetch("/api/cliente"),
            fetch("/api/funcionario")
        ]);

        if (!produtoResposta.ok)
            throw new Error("Produto não encontrado.");

        if (!clientesResposta.ok)
            throw new Error("Não foi possível carregar os clientes.");

        if (!funcionariosResposta.ok)
            throw new Error("Não foi possível carregar os funcionários.");

        const produto = await produtoResposta.json();
        const clientes = await clientesResposta.json();
        const funcionarios = await funcionariosResposta.json();

        if ((produto.prodQtd ?? 0) <= 0) {
            alert("Este produto está fora de estoque.");
            return;
        }

        compraProdutoId.value = produto.prodId;
        compraProdutoNome.value = produto.prodName;
        compraProdutoPreco.value =
            formatarPreco(Number(produto.prodPrecoDeVenda ?? 0));

        compraCliente.innerHTML = `
            <option value="">Selecione um cliente</option>
        `;

        for (const cliente of clientes) {
            compraCliente.innerHTML += `
                <option value="${cliente.codCliente}">
                    ${cliente.nome}
                </option>
            `;
        }

        compraFuncionario.innerHTML = `
            <option value="">Selecione um funcionário</option>
        `;

        for (const funcionario of funcionarios) {
            compraFuncionario.innerHTML += `
                <option value="${funcionario.fucId}">
                    ${funcionario.fucNome}
                </option>
            `;
        }

        const hoje = new Date().toISOString().split("T")[0];

        compraData.value = hoje;

        modalCompra.classList.remove("hidden");
    } catch (erro) {
        console.error(erro);

        alert(erro.message || "Não foi possível iniciar a compra.");
    }
}

async function salvarCompra(event) {
    event.preventDefault();

    const produtoId = Number(compraProdutoId.value);
    const clienteId = Number(compraCliente.value);
    const funcionarioId = Number(compraFuncionario.value);
    const data = compraData.value;

    try {
        const atendimentoResposta = await fetch("/api/atendimento", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                dataAtendimento: data,
                codCliente: clienteId,
                fucId: funcionarioId
            })
        });

        if (!atendimentoResposta.ok) {
            const mensagem = await atendimentoResposta.text();

            throw new Error(
                mensagem || "Não foi possível criar o atendimento."
            );
        }

        const atendimento = await atendimentoResposta.json();

        const compraResposta = await fetch("/api/compra", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                copDataCompra: data,
                codCliente: clienteId,
                prodId: produtoId,
                ateId: atendimento.ateId
            })
        });

        if (!compraResposta.ok) {
            const mensagem = await compraResposta.text();

            throw new Error(
                mensagem || "Não foi possível registrar a compra."
            );
        }

        fecharModalCompra();

        await carregarProdutos();
        await carregarCompras();

        alert("Compra realizada com sucesso!");
    } catch (erro) {
        console.error(erro);

        alert(erro.message || "Não foi possível realizar a compra.");
    }
}

function fecharModalCompra() {
    modalCompra.classList.add("hidden");
    formCompra.reset();
    compraProdutoId.value = "";
}


/* Reports */

async function carregarRelatorio(numero) {
    const rotas = {
        1: "clientes-emails",
        2: "produtos-estoque",
        3: "clientes-atendimentos",
        4: "media-salarial",
        5: "produtos-preco-estoque",
        6: "clientes-telefones",
        7: "atendimentos-cliente/1",
        8: "todos-produtos-estoque",
        9: "total-gasto-clientes",
        10: "produtos-por-funcionario"
    };

    try {
        const resposta = await fetch(
            `/api/relatorio/${rotas[numero]}`
        );

        if (!resposta.ok)
            throw new Error("Não foi possível carregar o relatório.");

        const dados = await resposta.json();

        if (numero === 4) {
            resultadoRelatorio.innerHTML = `
                <div class="relatorio-vazio">
                    <strong>Média salarial:</strong>
                    ${formatarPreco(dados.mediaSalarial)}
                </div>
            `;

            return;
        }

        if (dados.length === 0) {
            resultadoRelatorio.innerHTML = `
                <div class="relatorio-vazio">
                    Nenhum resultado encontrado.
                </div>
            `;

            return;
        }

        const colunas = Object.keys(dados[0]);

        let html = `
            <table class="tabela-relatorio">
                <thead>
                    <tr>
        `;

        for (const coluna of colunas) {
            html += `
                <th>
                    ${formatarNomeColuna(coluna)}
                </th>
            `;
        }

        html += `
                    </tr>
                </thead>

                <tbody>
        `;

        for (const item of dados) {
            html += "<tr>";

            for (const coluna of colunas) {
                let valor = item[coluna];

                if (valor === null || valor === undefined)
                    valor = "-";

                const colunaMinuscula = coluna.toLowerCase();

                if (
                    colunaMinuscula.includes("preco") ||
                    colunaMinuscula.includes("gasto") ||
                    colunaMinuscula.includes("salario")
                ) {
                    valor = formatarPreco(Number(valor));
                }
                else if (colunaMinuscula.includes("data")) {
                    valor = formatarData(valor);
                }

                html += `
                    <td>${valor}</td>
                `;
            }

            html += "</tr>";
        }

        html += `
                </tbody>
            </table>
        `;

        resultadoRelatorio.innerHTML = html;
    } catch (erro) {
        console.error(erro);

        resultadoRelatorio.innerHTML = `
            <div class="relatorio-vazio">
                ${erro.message || "Não foi possível carregar o relatório."}
            </div>
        `;
    }
}


/* Events */

btnNovoProduto.addEventListener("click", novoProduto);
btnFecharModal.addEventListener("click", fecharModal);
btnCancelar.addEventListener("click", fecharModal);
form.addEventListener("submit", salvarProduto);

btnNovoCliente.addEventListener("click", novoCliente);
btnFecharModalCliente.addEventListener(
    "click",
    fecharModalCliente
);
btnCancelarCliente.addEventListener(
    "click",
    fecharModalCliente
);
formCliente.addEventListener("submit", salvarCliente);

btnFecharModalCompra.addEventListener(
    "click",
    fecharModalCompra
);

btnCancelarCompra.addEventListener(
    "click",
    fecharModalCompra
);

formCompra.addEventListener("submit", salvarCompra);

modal.addEventListener("click", event => {
    if (event.target === modal)
        fecharModal();
});

modalCliente.addEventListener("click", event => {
    if (event.target === modalCliente)
        fecharModalCliente();
});

modalCompra.addEventListener("click", event => {
    if (event.target === modalCompra)
        fecharModalCompra();
});


/* Initial load */

carregarProdutos();
carregarClientes();
carregarCompras();