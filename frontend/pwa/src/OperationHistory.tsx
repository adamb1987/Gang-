import React, { useEffect, useState } from 'react'
import { getOperationHistory, listCrewForPlayer } from './api'

export default function OperationHistory() {
    const [history, setHistory] = useState<any[]>([])
    const [crewMap, setCrewMap] = useState<Record<string, any>>({})

    useEffect(() => {
        getOperationHistory().then((h: any) => setHistory(h)).catch(() => setHistory([]))
        listCrewForPlayer().then((c: any[]) => {
            const map: Record<string, any> = {}
            c.forEach(x => map[x.id] = x)
            setCrewMap(map)
        }).catch(() => setCrewMap({}))
    }, [])

    return (
        <section style={{ marginTop: 12 }}>
            <div style={{ color: 'var(--muted)', marginBottom: 6 }}>Recent Ops</div>
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
                {history.map(h => (
                    <div key={h.id} className="op">
                        <div>
                            <div className="op-name">{h.operationType}</div>
                            <div style={{ fontSize: 12, color: 'var(--muted)' }}>{new Date(h.startTimeUtc || h.start).toLocaleString()}</div>
                        </div>
                        <div style={{ textAlign: 'right' }}>
                            <div style={{ fontSize: 12 }}>{h.status}</div>
                            <div style={{ fontSize: 12 }}>
                                {h.crewLinks?.map((cl: any) => crewMap[cl.crewMemberId]?.name ?? cl.crewMemberId).join(', ')}
                            </div>
                        </div>
                    </div>
                ))}
                {history.length === 0 && <div style={{ color: 'var(--muted)' }}>No recent operations</div>}
            </div>
        </section>
    )
}
