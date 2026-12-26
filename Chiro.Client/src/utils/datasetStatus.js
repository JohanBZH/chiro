/**
 * Wording of the rebuild dialog, by the reason the backend gives for rebuilding.
 */
const WORDING = {
  incomplete: {
    title: "Import incomplet - Régénération de la base",
    explanation:
      "Le dernier import des données ne s'est pas terminé. La base est reconstruite à partir des fichiers sources.",
  },
  empty: {
    title: "Base de données vide - Génération de la base",
    explanation:
      "Aucune donnée n'est encore chargée. La base est construite à partir des fichiers sources.",
  },
};

/**
 * Turns the dataset status sent by the backend (GET /api/status) into what the
 * rebuild dialog displays.
 * @param {{state?: string, reason?: string, step?: string, progress?: number, error?: string, errorDetails?: string} | null} status
 * @returns {{visible: boolean, failed: boolean, title: string, explanation: string, percent: number, step: string, error: string, errorDetails: string}}
 */
export function describeDatasetStatus(status) {
  const state = status?.state;
  const wording = WORDING[status?.reason] || WORDING.empty;
  const progress = Number(status?.progress);

  return {
    // Nothing to show when the dataset is ready, or when there is no backend at all.
    visible: state === "rebuilding" || state === "failed",
    failed: state === "failed",
    title: wording.title,
    explanation: wording.explanation,
    percent: Number.isFinite(progress)
      ? Math.round(Math.min(Math.max(progress, 0), 1) * 100)
      : 0,
    step: status?.step || "",
    error: status?.error || "",
    // The full report to send to whoever debugs it; the short message if the backend sent nothing more.
    errorDetails: status?.errorDetails || status?.error || "",
  };
}
