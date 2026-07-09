interface StatusMessageProps {
  tone: 'success' | 'error' | 'info';
  children: string;
}

export function StatusMessage({ tone, children }: StatusMessageProps) {
  return (
    <div className={`status-message ${tone}`} role={tone === 'error' ? 'alert' : 'status'}>
      {children}
    </div>
  );
}
