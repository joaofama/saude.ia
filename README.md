# 🩺 Painel de Saúde Integral (Multi-Agent AI System)

Este projeto é uma plataforma *HealthTech* completa que utiliza uma arquitetura de **Múltiplos Agentes de Inteligência Artificial** para analisar dados físicos de um paciente e gerar um dossiê médico multidisciplinar. 

O sistema orquestra 5 especialistas virtuais rodando em paralelo/sequência para entregar recomendações de saúde, nutrição, treinos, psicologia e higiene do sono, permitindo a exportação do laudo final em PDF.

## 🚀 Tecnologias Utilizadas

**Back-end (A "Engenharia"):**
* C# (.NET 8+)
* ASP.NET Core Web API
* Arquitetura SOLID (Serviços, Modelos e Interfaces isolados)
* Integração nativa com a API do **Google Gemini (gemini-2.5-flash-lite)**
* Padrões de Resiliência: *Retry Pattern*, *Exponential Backoff* e *Timeouts* via `CancellationToken`.

**Front-end (A "Vitrine"):**
* Vue.js 3 (Composition API / `<script setup>`)
* `marked.js` (Renderização de Markdown gerado pela IA)
* `html2pdf.js` (Geração de relatórios PDF com layout de impressão)
* CSS Nativo (Dark Mode responsivo e Design System customizado)

---

## 🧠 Arquitetura do Sistema

### O Motor Backend (`Saude.Api`)
O coração do backend é o **`OrquestradorSaude`**. Ele recebe o peso, altura e idade do paciente e gerencia a execução de 5 agentes especialistas (`IAgenteIA`):
1. **Agente Clínico:** Avalia o IMC e TMB, gerando um laudo base.
2. **Agente Nutricionista:** Cria um cardápio formatado com 3 refeições baseando-se nas calorias.
3. **Agente Treinador:** Desenvolve uma rotina de exercícios de baixo impacto e segura.
4. **Agente Psicólogo:** Foca na mudança de hábitos e resiliência mental.
5. **Agente Especialista em Sono:** Cria um protocolo de higiene do sono para recuperação metabólica.


Toda a comunicação com o Google Gemini passa por um funil centralizado que garante que a API não quebre por limites de requisição (Rate Limit). O sistema conta com fallback automático, re-tentativas após 2 segundos e cancelamento forçado caso a IA demore mais de 20 segundos para responder.

### A Interface Frontend (`App.vue`)
O frontend foi desenhado pensando na experiência do usuário. Ele envia os dados, aguarda o processamento assíncrono e distribui o laudo gigante em **Abas de Navegação (Tabs)**.
* **Exportação Oculta:** O projeto utiliza uma técnica avançada de renderização onde o PDF não é um "print" da tela escura, mas sim uma `div` oculta, formatada em fundo branco (Padrão A4), garantindo um documento limpo e pronto para impressão.

---

## ⚙️ Como Executar o Projeto Localmente

### Pré-requisitos
* .NET SDK 8.0+
* Node.js v18+
* Uma chave de API gratuita do [Google AI Studio](https://aistudio.google.com/)

### Configurando o Back-end
1. Navegue até a pasta da API: `cd Saude.Api`
2. Adicione sua chave do Google Gemini no `appsettings.json` ou via *User Secrets*:
   ```json
   "GoogleAi": {
     "ApiKey": "SUA_CHAVE_AQUI"
   }```   
3. Rode o projeto: dotnet run (A API estará rodando em https://localhost:7173)

### Configurando o Front-end

1. Navegue até a pasta do Vue.js.
2. Instale as dependências: npm install
3. Inicie o servidor de desenvolvimento: npm run dev


