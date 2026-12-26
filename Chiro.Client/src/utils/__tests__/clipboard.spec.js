import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest'
import { copyText, selectText } from '../clipboard'

const setClipboard = (clipboard) =>
  Object.defineProperty(navigator, 'clipboard', { value: clipboard, configurable: true })

describe('copyText', () => {
  let element

  beforeEach(() => {
    element = document.createElement('pre')
    element.textContent = 'stack trace'
    document.body.appendChild(element)
    vi.spyOn(console, 'warn').mockImplementation(() => {})
  })

  afterEach(() => {
    element.remove()
    setClipboard(undefined)
    delete document.execCommand
    window.getSelection().removeAllRanges()
    vi.restoreAllMocks()
  })

  it('uses the Clipboard API when it is granted', async () => {
    const writeText = vi.fn().mockResolvedValue()
    setClipboard({ writeText })

    expect(await copyText('stack trace', element)).toBe(true)
    expect(writeText).toHaveBeenCalledWith('stack trace')
  })

  it('falls back to copying the selected element when the Clipboard API is refused', async () => {
    setClipboard({ writeText: vi.fn().mockRejectedValue(new Error('NotAllowedError')) })
    document.execCommand = vi.fn(() => true)

    expect(await copyText('stack trace', element)).toBe(true)
    expect(document.execCommand).toHaveBeenCalledWith('copy')
    expect(window.getSelection().toString()).toBe('stack trace')
  })

  it('falls back when there is no Clipboard API at all', async () => {
    setClipboard(undefined)
    document.execCommand = vi.fn(() => true)

    expect(await copyText('stack trace', element)).toBe(true)
  })

  it('reports failure but leaves the text selected when nothing works', async () => {
    setClipboard({ writeText: vi.fn().mockRejectedValue(new Error('NotAllowedError')) })
    document.execCommand = vi.fn(() => false)

    expect(await copyText('stack trace', element)).toBe(false)
    expect(window.getSelection().toString()).toBe('stack trace')
  })

  it('reports failure when there is nothing to fall back on', async () => {
    setClipboard(undefined)

    expect(await copyText('stack trace')).toBe(false)
  })
})

describe('selectText', () => {
  it('selects the whole content of the element', () => {
    const element = document.createElement('pre')
    element.textContent = 'line 1\nline 2'
    document.body.appendChild(element)

    selectText(element)

    expect(window.getSelection().toString()).toBe('line 1\nline 2')
    element.remove()
  })
})
