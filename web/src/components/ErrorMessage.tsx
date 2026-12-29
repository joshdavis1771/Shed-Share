import { ApiError } from '../api/client'

// Shows a ProblemDetails title, or each validation message
export default function ErrorMessage({ error }: { error: unknown }) {
  if (!error) return null

  const messages = error instanceof ApiError
    ? error.messages
    : [error instanceof Error ? error.message : 'Something went wrong.']

  return (
    <div role="alert" className="error">
      {messages.length === 1 ? (
        <p>{messages[0]}</p>
      ) : (
        <ul>
          {messages.map((message) => <li key={message}>{message}</li>)}
        </ul>
      )}
    </div>
  )
}
