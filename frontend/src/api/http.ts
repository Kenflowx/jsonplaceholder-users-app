export async function http<T>(url: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(url, {
    credentials: 'include',
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  })

  if (!response.ok) {
    const body = await response.json().catch(() => null)
    const validationErrors = body?.errors
      ? Object.values(body.errors).flat().join(' ')
      : null
    const message = body?.message ?? validationErrors ?? body?.title ?? `Error ${response.status}`
    throw new Error(message)
  }

  return response.status === 204 ? (undefined as T) : response.json()
}
