import { http } from './http'

export interface DestinationDto {
  id: number
  name: string
  country: string
  description: string
  pricePerPerson: number
  durationDays: number
}

export interface SaveDestinationDto {
  name: string
  country: string
  description: string
  pricePerPerson: number
  durationDays: number
}

export const getDestinations = () => http<DestinationDto[]>('/api/destinations')

export const getDestinationById = (id: number) => http<DestinationDto>(`/api/destinations/${id}`)

export const createDestination = (data: SaveDestinationDto) =>
  http<DestinationDto>('/api/destinations', { method: 'POST', body: JSON.stringify(data) })

export const updateDestination = (id: number, data: SaveDestinationDto) =>
  http<DestinationDto>(`/api/destinations/${id}`, { method: 'PUT', body: JSON.stringify(data) })

export const deleteDestination = (id: number) =>
  http<void>(`/api/destinations/${id}`, { method: 'DELETE' })
