<script setup>
import { ref, computed, onMounted, onUnmounted } from "vue";
import { fetchDatasetStatus } from "../services/photinoService";
import { describeDatasetStatus } from "../utils/datasetStatus";
import { copyText } from "../utils/clipboard";

// The backend rebuilds its database at startup when it finds it empty or left
// incomplete by an interrupted import. That takes minutes, so this dialog blocks
// the app meanwhile and shows how far the rebuild has got.

const POLL_INTERVAL_MS = 500;

const status = ref(null);
const view = computed(() => describeDatasetStatus(status.value));

let timer = null;
let unmounted = false;

const poll = async () => {
  try {
    status.value = await fetchDatasetStatus();
  } catch (error) {
    // No backend at all (e.g. `npm run dev` in a plain browser): nothing to show.
    // In the middle of a rebuild a failed request must not hide the dialog,
    // so in that case keep the last known status and ask again.
    if (status.value?.state !== "rebuilding") return;
  }

  if (!unmounted && status.value?.state === "rebuilding") {
    timer = setTimeout(poll, POLL_INTERVAL_MS);
  }
};

onMounted(poll);

// Copying the error report. "manual" means the webview refused clipboard access:
// the report is then left selected so that Ctrl+C works.
const detailsBlock = ref(null);
const copyState = ref("idle"); // idle | copied | manual

const copyDetails = async () => {
  const copied = await copyText(view.value.errorDetails, detailsBlock.value);
  copyState.value = copied ? "copied" : "manual";
};

onUnmounted(() => {
  unmounted = true;
  clearTimeout(timer);
});
</script>

<template>
  <!-- persistent: no way to dismiss it, the app is unusable without its data -->
  <v-dialog
    :model-value="view.visible"
    persistent
    :max-width="view.failed ? 760 : 560"
  >
    <v-card>
      <v-card-title class="text-h6 text-wrap pt-5 px-6">
        <v-icon
          start
          :icon="view.failed ? 'mdi-alert-circle' : 'mdi-database-refresh'"
          :color="view.failed ? 'error' : 'primary'"
        ></v-icon>
        {{ view.title }}
      </v-card-title>

      <v-card-text class="px-6 pb-6">
        <template v-if="view.failed">
          <v-alert
            type="error"
            variant="tonal"
            title="La régénération a échoué"
          >
            {{ view.error }}
          </v-alert>

          <p class="text-body-2 mt-4 mb-2">
            Si le problème persiste, copiez le rapport ci-dessous et
            transmettez-le tel quel.
          </p>
          <pre ref="detailsBlock" class="error-details">{{ view.errorDetails }}</pre>

          <div class="d-flex align-center flex-wrap mt-3">
            <v-btn
              color="primary"
              variant="tonal"
              prepend-icon="mdi-content-copy"
              class="mr-3"
              @click="copyDetails"
            >
              Copier le rapport
            </v-btn>
            <span
              v-if="copyState === 'copied'"
              class="text-body-2 text-success"
            >
              Rapport copié dans le presse-papiers.
            </span>
            <span
              v-else-if="copyState === 'manual'"
              class="text-body-2 text-warning"
            >
              Copie automatique impossible : le rapport est sélectionné,
              appuyez sur Ctrl+C.
            </span>
          </div>

          <p class="text-body-2 mt-4 mb-0">
            Corrigez le problème, puis relancez l'application.
          </p>
        </template>

        <template v-else>
          <p class="mb-2">{{ view.explanation }}</p>
          <p class="text-body-2 text-medium-emphasis mb-4">
            Cette opération dure quelques minutes. Ne fermez pas l'application.
          </p>

          <v-progress-linear
            :model-value="view.percent"
            color="primary"
            height="22"
            rounded
          >
            <strong>{{ view.percent }} %</strong>
          </v-progress-linear>

          <p class="text-caption text-medium-emphasis mt-2 mb-0">
            {{ view.step || "Préparation..." }}
          </p>
        </template>
      </v-card-text>
    </v-card>
  </v-dialog>
</template>

<style scoped>
/* The report must be selectable by hand too: it is the fallback when the
   webview refuses clipboard access. */
.error-details {
  max-height: 220px;
  overflow: auto;
  padding: 12px;
  border-radius: 4px;
  background: rgba(0, 0, 0, 0.06);
  font-size: 12px;
  line-height: 1.5;
  white-space: pre-wrap;
  word-break: break-word;
  user-select: text;
  cursor: text;
}
</style>
