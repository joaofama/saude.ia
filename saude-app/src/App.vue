<script setup>
import { ref, computed } from "vue";
import { marked } from "marked";
import html2pdf from "html2pdf.js"; // <-- Importação da biblioteca de PDF

// Estado do Formulário
const peso = ref("");
const altura = ref("");
const idade = ref("");
const carregando = ref(false);
const gerandoPdf = ref(false); // <-- Estado visual do botão de PDF
const erro = ref("");

// Estado do Relatório
const dadosSaude = ref(null);
const abaAtiva = ref("laudoClinico");
const areaPdf = ref(null); // <-- Referência para a div oculta do PDF

const listaAbas = [
  { id: "laudoClinico", icone: "👨‍⚕️", titulo: "Clínico" },
  { id: "nutricao", icone: "🍽️", titulo: "Alimentação" },
  { id: "treino", icone: "🏋️‍♂️", titulo: "Atividade Física" },
  { id: "psicologia", icone: "🧠", titulo: "Saúde Mental" },
  { id: "sono", icone: "🌙", titulo: "Sono" },
];

const conteudoAbaAtiva = computed(() => {
  if (!dadosSaude.value) return "";
  return marked(dadosSaude.value[abaAtiva.value] || "");
});

// Função para processar os textos do PDF
const renderizarMarkdown = (texto) => marked(texto || "");

const analisarPerfil = async () => {
  if (!peso.value || !altura.value || !idade.value) {
    erro.value = "Preencha todos os campos.";
    return;
  }

  carregando.value = true;
  erro.value = "";

  try {
    const resposta = await fetch("https://localhost:7173/api/Saude/analisar", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        peso: Number(peso.value),
        altura: Number(altura.value),
        idade: Number(idade.value),
      }),
    });

    if (!resposta.ok) throw new Error("Falha na comunicação com a API");

    const json = await resposta.json();
    dadosSaude.value = json.relatorio;
    abaAtiva.value = "laudoClinico";
  } catch (e) {
    erro.value = "Não foi possível conectar à API C#. Verifique o servidor.";
    console.error(e);
  } finally {
    carregando.value = false;
  }
};

// === LÓGICA DE EXPORTAÇÃO PARA PDF ===
const exportarParaPDF = () => {
  gerandoPdf.value = true;

  // Configurações do arquivo PDF
  const opcoes = {
    margin: 15,
    filename: `Laudo_Saude_${idade.value}anos.pdf`,
    image: { type: "jpeg", quality: 0.98 },
    html2canvas: { scale: 2 }, // Melhora a resolução do texto
    jsPDF: { unit: "mm", format: "a4", orientation: "portrait" },
  };

  // Pega a DIV oculta que montamos no final do template e gera o PDF
  html2pdf()
    .set(opcoes)
    .from(areaPdf.value)
    .save()
    .then(() => {
      gerandoPdf.value = false;
    });
};
</script>

<template>
  <div class="painel-dark">
    <div class="cabecalho-principal">
      <h1>🩺 Painel de Saúde Integral</h1>
    </div>

    <div class="card form-card">
      <h3 class="sessao-titulo">DADOS DE PERFIL EDITÁVEIS</h3>
      <div class="form-row">
        <div class="input-group">
          <label>Peso (kg):</label>
          <input
            type="number"
            v-model="peso"
            step="0.1"
            placeholder="Ex: 125"
          />
        </div>
        <div class="input-group">
          <label>Altura (m):</label>
          <input
            type="number"
            v-model="altura"
            step="0.01"
            placeholder="Ex: 1.75"
          />
        </div>
        <div class="input-group">
          <label>Idade:</label>
          <input type="number" v-model="idade" placeholder="Ex: 44" />
        </div>
        <div class="input-group btn-group">
          <button @click="analisarPerfil" :disabled="carregando">
            {{ carregando ? "Analisando..." : "Analisar Perfil" }}
          </button>
        </div>
      </div>
      <div v-if="erro" class="erro">{{ erro }}</div>
    </div>

    <div v-if="dadosSaude" class="resultados-container">
      <div class="card metricas-card">
        <div class="metrica">
          <h2>IMC: {{ dadosSaude.imc }}</h2>
        </div>
        <div class="metrica divider"></div>
        <div class="metrica">
          <h2>TMB: {{ dadosSaude.tmb }} kcal</h2>
        </div>
        <div class="metrica divider"></div>
        <div class="metrica">
          <button
            class="btn-pdf"
            @click="exportarParaPDF"
            :disabled="gerandoPdf"
          >
            {{ gerandoPdf ? "Gerando..." : "📄 Baixar PDF" }}
          </button>
        </div>
      </div>

      <div class="abas-navegacao">
        <button
          v-for="aba in listaAbas"
          :key="aba.id"
          class="aba-btn"
          :class="{ ativa: abaAtiva === aba.id }"
          @click="abaAtiva = aba.id"
        >
          <span class="aba-icone">{{ aba.icone }}</span>
          <span class="aba-titulo">{{ aba.titulo }}</span>
        </button>
      </div>

      <div class="card conteudo-card">
        <div class="conteudo-relatorio" v-html="conteudoAbaAtiva"></div>
      </div>
    </div>

    <div style="display: none">
      <div ref="areaPdf" class="layout-pdf">
        <div class="pdf-header">
          <h1 style="color: #2e7d32; text-align: center; margin-bottom: 5px">
            Dossiê de Saúde Integral
          </h1>
          <p
            style="
              text-align: center;
              color: #555;
              margin-top: 0;
              font-size: 14px;
            "
          >
            Gerado por Inteligência Artificial Médica
          </p>
          <hr style="border-top: 1px solid #ccc; margin: 20px 0" />
        </div>

        <div
          class="pdf-resumo"
          style="
            background-color: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 30px;
          "
        >
          <h3 style="margin-top: 0; color: #333">Resumo do Paciente</h3>
          <p>
            <strong>Idade:</strong> {{ idade }} anos &nbsp;&nbsp;|&nbsp;&nbsp;
            <strong>Peso:</strong> {{ peso }} kg &nbsp;&nbsp;|&nbsp;&nbsp;
            <strong>Altura:</strong> {{ altura }} m
          </p>
          <p style="margin-bottom: 0">
            <strong>IMC Calculado:</strong>
            {{ dadosSaude?.imc }} &nbsp;&nbsp;|&nbsp;&nbsp;
            <strong>TMB:</strong> {{ dadosSaude?.tmb }} kcal
          </p>
        </div>

        <div
          v-for="aba in listaAbas"
          :key="`pdf-${aba.id}`"
          style="margin-bottom: 40px; page-break-inside: avoid"
        >
          <h2
            style="
              color: #1565c0;
              border-bottom: 2px solid #e0e0e0;
              padding-bottom: 5px;
            "
          >
            {{ aba.icone }} {{ aba.titulo }}
          </h2>
          <div
            class="pdf-texto"
            v-html="renderizarMarkdown(dadosSaude?.[aba.id])"
          ></div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
/* (Mantenha todo o seu CSS anterior aqui: .painel-dark, .card, etc...) */

.painel-dark {
  background-color: #121212;
  color: #e0e0e0;
  min-height: 100vh;
  padding: 40px 20px;
  font-family: "Segoe UI", Roboto, Helvetica, Arial, sans-serif;
}
.cabecalho-principal h1 {
  text-align: center;
  color: #ffffff;
  margin-top: 0;
  margin-bottom: 30px;
  font-weight: 500;
  letter-spacing: 0.5px;
}
.card {
  background-color: #1e1e1e;
  border-radius: 12px;
  padding: 25px 30px;
  margin-bottom: 20px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.4);
  max-width: 850px;
  margin-left: auto;
  margin-right: auto;
  border: 1px solid #2a2a2a;
}
.sessao-titulo {
  font-size: 13px;
  color: #888;
  text-transform: uppercase;
  letter-spacing: 1.5px;
  margin-top: 0;
  margin-bottom: 20px;
  font-weight: 600;
}
.form-row {
  display: flex;
  gap: 20px;
  align-items: flex-end;
}
.input-group {
  flex: 1;
  display: flex;
  flex-direction: column;
}
.btn-group {
  flex: 1.2;
}
label {
  font-size: 14px;
  color: #aaa;
  margin-bottom: 8px;
  font-weight: 500;
}
input {
  width: 100%;
  box-sizing: border-box;
  padding: 14px;
  background-color: #121212;
  border: 1px solid #333;
  border-radius: 8px;
  color: #fff;
  font-size: 16px;
  transition: all 0.3s ease;
}
input:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 2px rgba(59, 130, 246, 0.2);
}
button {
  width: 100%;
  padding: 15px;
  background-color: #4caf50;
  color: white;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-weight: 600;
  font-size: 16px;
  letter-spacing: 0.5px;
  transition:
    background-color 0.3s,
    transform 0.1s;
}
button:hover:not(:disabled) {
  background-color: #43a047;
}
button:active:not(:disabled) {
  transform: scale(0.98);
}
button:disabled {
  background-color: #333;
  color: #777;
  cursor: not-allowed;
}
.erro {
  margin-top: 20px;
  color: #ff5252;
  background-color: rgba(255, 82, 82, 0.1);
  padding: 12px;
  border-radius: 8px;
  text-align: center;
  border: 1px solid rgba(255, 82, 82, 0.2);
}
.metricas-card {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 40px;
  padding: 30px;
  background: linear-gradient(145deg, #1e1e1e, #242424);
}
.metrica {
  text-align: center;
}
.metrica h2 {
  margin: 0;
  font-size: 34px;
  color: #ffffff;
  letter-spacing: 1px;
  font-weight: 700;
}
.divider {
  width: 2px;
  height: 50px;
  background-color: #333;
}
.abas-navegacao {
  display: flex;
  gap: 12px;
  max-width: 850px;
  margin: 0 auto 20px auto;
  overflow-x: auto;
  padding-bottom: 5px;
}
.aba-btn {
  flex: 1;
  background-color: #242424;
  color: #999;
  padding: 18px 10px;
  border-radius: 12px;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
  border: 2px solid #2a2a2a;
  transition: all 0.2s ease;
}
.aba-btn:hover {
  background-color: #2a2a2a;
  color: #ccc;
}
.aba-btn.ativa {
  background-color: #1e293b;
  border-color: #3b82f6;
  color: #ffffff;
  box-shadow: 0 4px 12px rgba(59, 130, 246, 0.15);
}
.aba-icone {
  font-size: 26px;
}
.aba-titulo {
  font-size: 14px;
  font-weight: 600;
}
.conteudo-card {
  border-top: 3px solid #3b82f6;
  min-height: 250px;
}
.conteudo-relatorio {
  font-size: 16.5px;
  line-height: 1.7;
  color: #d1d5db;
}
.conteudo-relatorio :deep(h2),
.conteudo-relatorio :deep(h3) {
  color: #ffffff;
  margin-top: 0;
  font-weight: 600;
}
.conteudo-relatorio :deep(strong) {
  color: #60a5fa;
  font-weight: 600;
}
.conteudo-relatorio :deep(ul) {
  padding-left: 20px;
}
.conteudo-relatorio :deep(li) {
  margin-bottom: 12px;
}

/* === NOVO CSS PARA O BOTÃO PDF === */
.btn-pdf {
  background-color: #eab308; /* Amarelo vibrante para destacar */
  color: #1a1a1a;
  padding: 10px 20px;
  border-radius: 8px;
  font-size: 14px;
  font-weight: bold;
  border: none;
  cursor: pointer;
  transition: all 0.2s;
}
.btn-pdf:hover {
  background-color: #ca8a04;
}

/* === NOVO CSS PARA A ESTRUTURA DO PDF === */
.layout-pdf {
  font-family: Arial, sans-serif; /* Fontes limpas para impressão */
  padding: 30px;
  background-color: white; /* Fundo branco garantido */
  color: #000; /* Texto preto puro */
}

/* Força estilos de impressão no Markdown renderizado para o PDF */
.pdf-texto :deep(h2),
.pdf-texto :deep(h3) {
  color: #222;
  margin-top: 15px;
  font-weight: bold;
}
.pdf-texto :deep(strong) {
  color: #000;
  font-weight: bold;
}
.pdf-texto :deep(p) {
  margin-bottom: 15px;
  line-height: 1.6;
  font-size: 14px;
  color: #222;
}
.pdf-texto :deep(li) {
  margin-bottom: 8px;
  font-size: 14px;
  color: #222;
}

@media (max-width: 768px) {
  .form-row {
    flex-direction: column;
    align-items: stretch;
    gap: 15px;
  }
  .metricas-card {
    flex-direction: column;
    gap: 20px;
    padding: 20px;
  }
  .divider {
    width: 100%;
    height: 2px;
  }
  .abas-navegacao {
    justify-content: flex-start;
  }
  .aba-btn {
    min-width: 110px;
    padding: 15px 10px;
  }
  .metrica h2 {
    font-size: 28px;
  }
}
</style>
