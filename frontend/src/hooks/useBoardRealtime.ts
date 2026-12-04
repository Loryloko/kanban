import { useEffect } from 'react'
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import { useQueryClient } from '@tanstack/react-query'
import { TOKEN_KEY } from '../api/client'

const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5299'

export function useBoardRealtime(boardId: number) {
  const qc = useQueryClient()

  useEffect(() => {
    const connection = new HubConnectionBuilder()
      .withUrl(`${API_URL}/hubs/board`, {
        accessTokenFactory: () => localStorage.getItem(TOKEN_KEY) ?? '',
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build()

    connection.on('BoardChanged', () => {
      qc.invalidateQueries({ queryKey: ['board', boardId] })
    })
    connection.onreconnected(() => connection.invoke('JoinBoard', boardId))

    connection
      .start()
      .then(() => connection.invoke('JoinBoard', boardId))
      .catch(console.error)

    return () => {
      connection.stop()
    }
  }, [boardId, qc])
}