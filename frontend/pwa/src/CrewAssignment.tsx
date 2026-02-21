import React, { useEffect, useState } from 'react'
import { listCrewForPlayer } from './api'

export default function CrewAssignment({ onChange, max = 3 }: { onChange: (ids: string[]) => void, max?: number }) {
    const [crew, setCrew] = useState<any[]>([])
    const [selected, setSelected] = useState<string[]>([])

    useEffect(() => {
        listCrewForPlayer().then((c: any) => setCrew(c)).catch(() => setCrew([]))
    }, [])

    useEffect(() => onChange(selected), [selected])

    function toggle(id: string) {
        if (selected.includes(id)) setSelected(selected.filter(s => s !== id))
        else if (selected.length < max) setSelected([...selected, id])
    }

    return (
        <section style={{ margin: '8px 0' }}>
            <div style={{ color: 'var(--muted)', marginBottom: 6 }}>Crew • select up to {max}</div>
            <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
                {crew.map(c => (
                    <button key={c.id} onClick={() => toggle(c.id)} className={`crew-btn ${selected.includes(c.id) ? 'active' : ''}`}>
                        <div style={{ fontWeight: 700 }}>{c.name}</div>
                        <div style={{ fontSize: 12, color: 'var(--muted)' }}>{c.intimidation} / {c.stealth}</div>
                    </button>
                ))}
                {crew.length === 0 && <div style={{ color: 'var(--muted)' }}>No crew</div>}
            </div>
        </section>
    )
}
