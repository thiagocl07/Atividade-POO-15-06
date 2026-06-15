# Sistema de Emissão de Certificados Acadêmicos

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)

Um projeto desenvolvido em **C#** para demonstrar a aplicação prática de **Programação Orientada a Objetos (POO)**. O foco deste sistema está na separação de responsabilidades e desacoplamento de componentes através do uso de **Interfaces** e **Injeção de Dependência**.

## 📌 Visão Geral

O objetivo principal deste projeto é modelar o fluxo de emissão de um certificado acadêmico. O sistema valida regras de negócio específicas antes de permitir a emissão, e utiliza diferentes implementações concretas (injetadas dinamicamente) para emissão, registro e notificação.

## ✨ Funcionalidades e Regras de Negócio

- **Validação de Carga Horária:** Só é permitida a emissão de certificados para cursos com carga horária igual ou superior a 20 horas.
- **Validação de Conclusão:** O sistema impede a emissão de certificados para alunos que não marcaram o curso como concluído.
- **Extensibilidade (Desacoplamento):** O fluxo principal permite a fácil troca dos serviços de notificação (E-mail, SMS), de registro (Console, Memória) e do formato do certificado (HTML, PDF), sem a necessidade de alterar a lógica interna do serviço orquestrador.

## 🏗️ Estrutura do Projeto

O sistema é dividido nos seguintes namespaces/pastas, focando em separação de responsabilidades (SOLID):

- **`/Entidades`**: Contém as classes de domínio (`Aluno`, `Curso` e `Certificado`). Elas possuem construtores para auto-validação e propriedades com encapsulamento `private set`.
- **`/Interfaces`**: Define os contratos que o sistema deve respeitar (`IEmissorDeCertificado`, `IRegistroDeCertificado`, `INotificador`).
- **`/Implementacoes`**: Contém as implementações concretas dos contratos.
  - *Emissão*: `EmissorCertificadoPdf`, `EmissorCertificadoHtml`.
  - *Notificação*: `EmailNotificador`, `SmsNotificador`.
  - *Registro*: `RegistroCertificadoConsole`, `RegistroCertificadoMemoria`.
- **`/Servicos`**: A classe `CertificadoService` atua como orquestradora do processo e responsável por validar as regras de negócio usando as interfaces.

## 🚀 Como Executar

### Pré-requisitos
- [.NET SDK](https://dotnet.microsoft.com/download) (versão 8.0 ou superior recomendada).

### Passo a Passo

1. **Clone o repositório**
   ```bash
   git clone https://github.com/thiagocl07/Atividade-POO-15-06.git
   cd Atividade-POO-15-06
   ```

2. **Compile e execute o projeto**
   ```bash
   dotnet run
   ```

3. **Verifique os logs no console**
   A aplicação executará diversos cenários definidos no `Program.cs`, demonstrando emissões bem-sucedidas (com troca de implementações via injeção de dependência) e tratamento de falhas nas regras de negócio.
