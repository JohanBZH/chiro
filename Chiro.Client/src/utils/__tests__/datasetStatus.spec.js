import { describe, it, expect } from 'vitest'
import { describeDatasetStatus } from '../datasetStatus'

describe('describeDatasetStatus', () => {
  it('is hidden when the dataset is ready', () => {
    expect(describeDatasetStatus({ state: 'ready' }).visible).toBe(false)
  })

  it('is hidden when there is no backend status at all', () => {
    expect(describeDatasetStatus(null).visible).toBe(false)
    expect(describeDatasetStatus(undefined).visible).toBe(false)
  })

  it('announces an incomplete import while rebuilding', () => {
    const view = describeDatasetStatus({
      state: 'rebuilding',
      reason: 'incomplete',
      step: 'Sites Natura 2000',
      progress: 0.424,
    })

    expect(view.visible).toBe(true)
    expect(view.failed).toBe(false)
    expect(view.title).toBe('Import incomplet - Régénération de la base')
    expect(view.percent).toBe(42)
    expect(view.step).toBe('Sites Natura 2000')
  })

  it('uses a different title for a database that was never filled', () => {
    const view = describeDatasetStatus({ state: 'rebuilding', reason: 'empty' })

    expect(view.visible).toBe(true)
    expect(view.title).toBe('Base de données vide - Génération de la base')
  })

  it('stays visible and carries the error when the rebuild failed', () => {
    const view = describeDatasetStatus({
      state: 'failed',
      reason: 'incomplete',
      error: 'The source data directory was not found',
    })

    expect(view.visible).toBe(true)
    expect(view.failed).toBe(true)
    expect(view.error).toBe('The source data directory was not found')
  })

  it('exposes the full error report, or the short message when there is none', () => {
    const detailed = describeDatasetStatus({
      state: 'failed',
      error: 'disk full',
      errorDetails: 'System.IO.IOException: disk full\n   at Import()',
    })
    expect(detailed.errorDetails).toBe('System.IO.IOException: disk full\n   at Import()')

    const short = describeDatasetStatus({ state: 'failed', error: 'disk full' })
    expect(short.errorDetails).toBe('disk full')
  })

  it('keeps the percentage between 0 and 100', () => {
    expect(describeDatasetStatus({ state: 'rebuilding', progress: -0.2 }).percent).toBe(0)
    expect(describeDatasetStatus({ state: 'rebuilding', progress: 1.7 }).percent).toBe(100)
    expect(describeDatasetStatus({ state: 'rebuilding' }).percent).toBe(0)
    expect(describeDatasetStatus({ state: 'rebuilding', progress: 'abc' }).percent).toBe(0)
  })
})
