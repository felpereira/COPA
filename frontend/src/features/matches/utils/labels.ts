import type { MatchStage, MatchStatus } from '../../../types/matches'

const stageLabels: Record<string, string> = {
  Groups: 'Rodada 18',
  RoundOf16: 'Rodada 18',
  QuarterFinals: 'Rodada 18',
  SemiFinals: 'Rodada 18',
  Final: 'Rodada 18',
}

const statusLabels: Record<string, string> = {
  Scheduled: 'Agendada',
  InProgress: 'Em andamento',
  Finished: 'Encerrada',
}

export function getStageLabel(stage: MatchStage): string {
  return stageLabels[stage] ?? String(stage)
}

export function getStatusLabel(status: MatchStatus): string {
  return statusLabels[status] ?? String(status)
}
