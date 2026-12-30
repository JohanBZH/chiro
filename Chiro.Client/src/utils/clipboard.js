/**
 * Selects the whole text of an element, as if the user had dragged over it.
 * @param {Element} element
 */
export function selectText(element) {
  const range = document.createRange();
  range.selectNodeContents(element);

  const selection = window.getSelection();
  selection.removeAllRanges();
  selection.addRange(range);
}

/**
 * Copies text to the system clipboard.
 *
 * The async Clipboard API is tried first. Embedded webviews do not all grant it
 * (WebKitGTK on Linux often refuses), so the fallback selects `fallbackElement`,
 * which must display the same text, and asks the browser to copy the selection.
 * If that fails too, the text is left selected: Ctrl+C then does the job.
 *
 * @param {string} text - The text to copy.
 * @param {Element|null} fallbackElement - An element showing `text`, used when the Clipboard API is refused.
 * @returns {Promise<boolean>} True if the text reached the clipboard.
 */
export async function copyText(text, fallbackElement = null) {
  try {
    if (navigator.clipboard?.writeText) {
      await navigator.clipboard.writeText(text);
      return true;
    }
  } catch (error) {
    console.warn("[Clipboard] Clipboard API refused, falling back to selection copy:", error);
  }

  if (!fallbackElement) return false;

  selectText(fallbackElement);

  try {
    return typeof document.execCommand === "function" && document.execCommand("copy") === true;
  } catch (error) {
    console.warn("[Clipboard] Selection copy failed:", error);
    return false;
  }
}
