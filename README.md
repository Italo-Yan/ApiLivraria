# 📚 BookStore API

Bem-vindo ao projeto **BookStore API**! Este é um sistema de gerenciamento de livraria desenvolvido em C# com .NET. O objetivo é permitir o controle de estoque de livros de forma simples e organizada.

## 🚀 O que este projeto faz?

Esta API permite que você realize as operações fundamentais (CRUD) de uma livraria:
1.  **Criar** novos livros.
2.  **Listar** todos os livros disponíveis.
3.  **Buscar** detalhes de um livro específico.
4.  **Atualizar** informações (como preço ou estoque).
5.  **Excluir** livros do sistema.

## 🛠️ Tecnologias Utilizadas

* **C#**: A linguagem de programação principal.
* **ASP.NET Core Web API**: O framework para criar a API.
* **Swagger**: Interface visual para testar os endpoints direto no navegador.
* **Armazenamento em Memória**: Utilizei uma lista estática para simular um banco de dados (os dados são resetados ao reiniciar a aplicação).

## 📂 Estrutura do Projeto

O projeto foi organizado para facilitar o entendimento e manutenção:

* **Controllers**: O "cérebro" da API. Recebe os pedidos (endpoints) e decide o que fazer.
* **Entities**: A representação real do Livro (como ele é salvo no sistema).
* **Models**: Modelos de entrada de dados (o que o usuário envia para criar um livro).
* **Enums**: Listas fixas de opções (ex: Gênero do livro: Ficção, Romance, etc).

## 🔌 Endpoints (Como usar)

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| **POST** | `/api/books` | Cria um novo livro. |
| **GET** | `/api/books` | Lista todos os livros cadastrados. |
| **GET** | `/api/books/{id}` | Busca um livro pelo seu ID único. |
| **PUT** | `/api/books/{id}` | Atualiza os dados de um livro. |
| **DELETE** | `/api/books/{id}` | Remove um livro do estoque. |

## ✅ Regras de Negócio

* Não é permitido cadastrar livros com **Título** e **Autor** duplicados.
* O **Preço** não pode ser negativo.
* O **Estoque** não pode ser negativo.
* Campos de texto (Título/Autor) devem ter no mínimo 2 caracteres.

---
*Projeto desenvolvido para fins de estudo de arquitetura .NET e C#.*