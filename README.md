# 📊 Gerenciador de Finanças Pessoais

![Status](https://img.shields.io/badge/status-em%20desenvolvimento-yellow)

Um simples, porém funcional, gerenciador de finanças pessoais desenvolvido em C# e .NET para ser executado via console. Este projeto foi criado como parte dos estudos em desenvolvimento de software com a tecnologia .NET.

## 📝 Sobre o Projeto

O objetivo deste projeto é oferecer uma ferramenta de linha de comando para que o usuário possa registrar e acompanhar suas receitas e despesas de forma rápida e intuitiva, ajudando a manter um controle básico sobre sua vida financeira.

## ✨ Funcionalidades

O programa oferece um menu interativo com as seguintes opções:

-   **Adicionar Receita:** Permite registrar uma entrada de dinheiro.
-   **Adicionar Despesa:** Permite registrar uma saída de dinheiro.
-   **Listar Todas as Transações:** Exibe um histórico de todas as receitas e despesas registradas.
-   **Exibir Saldo Atual:** Calcula e mostra o balanço financeiro atual (Receitas - Despesas).
-   **Salvar Dados:** Persiste as informações em um arquivo para que não sejam perdidas ao fechar o programa.
-   **Sair:** Encerra a aplicação.

## 🚀 Começando

Siga as instruções abaixo para executar o projeto em seu ambiente local.

### Pré-requisitos

É necessário ter o .NET SDK instalado em sua máquina.

-   [.NET 8.0 SDK (ou superior)](https://dotnet.microsoft.com/download)

### Instalação e Execução

1.  **Clone o repositório (exemplo):**
    ```bash
    git clone [https://github.com/seu-usuario/gerenciador-financas.git](https://github.com/seu-usuario/gerenciador-financas.git)
    ```

2.  **Navegue até a pasta do projeto:**
    ```bash
    cd gerenciador-financas/GestorFinanceiro
    ```
    *Certifique-se de estar na pasta que contém o arquivo `.csproj`.*

3.  **Execute a aplicação:**
    ```bash
    dotnet run
    ```

## 🧑‍💻 Como Usar

Após iniciar o programa, um menu será exibido no terminal. Basta digitar o número da opção desejada e pressionar `Enter` para interagir com o sistema.

## 🔮 Melhorias Futuras

Este projeto está em constante evolução. Os próximos passos planejados são:

-   [ ] Validação de dados de entrada (impedir valores negativos, textos em campos numéricos, etc.).
-   [ ] Edição e exclusão de transações existentes.
-   [ ] Categorização de despesas e receitas (Ex: Moradia, Lazer, Salário).
-   [ ] Geração de relatórios simples (Ex: resumo do mês).
-   [ ] Persistência de dados em um formato mais robusto como JSON ou um banco de dados SQLite.


