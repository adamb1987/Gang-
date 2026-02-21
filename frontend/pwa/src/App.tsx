import React, { useEffect, useState } from 'react'
import { createPlayer, getPlayer, listDistricts, startOperation, getPendingOperations } from './api'
import CrewAssignment from './CrewAssignment'
import OperationHistory from './OperationHistory'
import MapView from './MapView'

function Countdown({ end }: { end: string }) {
    const [now, setNow] = useState(Date.now())
    useEffect(() => {
        const id = setInterval(() => setNow(Date.now()), 500)
        return () => clearInterval(id)
    }, [])

    const remaining = Math.max(0, Math.floor((new Date(end).getTime() - now) / 1000))
    return <div className="countdown">{remaining}s</div>
}

export default function App() {
    const [playerId, setPlayerId] = useState<string | null>(null)
    const [player, setPlayer] = useState<any>(null)
    const [districts, setDistricts] = useState<any[]>([])
    const [ops, setOps] = useState<any[]>([])
    const [selectedCrew, setSelectedCrew] = useState<string[]>([])

    useEffect(() => {
        const stored = localStorage.getItem('playerId')
        const token = localStorage.getItem('token')
        if (stored && token) {
            setPlayerId(stored)
            getPlayer(stored).then(setPlayer).catch(() => {
                localStorage.removeItem('playerId')
                localStorage.removeItem('token')
            })
        } else {
            // perform login which creates a player and returns token
            (async () => {
                try {
                    const res: any = await (await import('./api')).login('Player')
                    localStorage.setItem('token', res.token)
                    localStorage.setItem('playerId', res.player.id)
                    setPlayerId(res.player.id)
                    setPlayer(res.player)
                } catch (e) {
                    console.error(e)
                }
            })()
        }

        listDistricts().then((d: any) => setDistricts(d)).catch(() => setDistricts([]))

        const poll = () => getPendingOperations().then((list: any) => setOps(list)).catch(() => setOps([]))
        poll()
        const id = setInterval(poll, 5000)
        return () => clearInterval(id)
    }, [])

    const [selectedDistrict, setSelectedDistrict] = useState<any | null>(null)

    async function handleStart() {
        if (!playerId || !selectedDistrict) return

        await startOperation({ playerId, districtId: selectedDistrict.id, crewIds: selectedCrew, operationType: 'extort', durationSeconds: 90 })
        // refresh
        const list = await getPendingOperations()
        setOps(list)
    }

    return (
        <div className="app">
            <header className="header">Gangsters OC — Quick Sessions</header>
            <main>
                <section className="resources">Money: {player?.resources?.money ?? 0} • Heat: {player?.resources?.heat ?? 0}</section>

                <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8 }}>
                    <button onClick={async () => {
                        const refresh = localStorage.getItem('refresh')
                        if (refresh) {
                            await (await import('./api')).logout(refresh).catch(() => { })
                        }
                        localStorage.removeItem('token')
                        localStorage.removeItem('refresh')
                        localStorage.removeItem('playerId')
                        window.location.reload()
                    }}>Logout</button>
                </div>

                <MapView districts={districts} selectedId={selectedDistrict?.id} onSelect={d => setSelectedDistrict(d)} />

                <div style={{ display: 'flex', gap: 8, margin: '8px 0', alignItems: 'center' }}>
                    <button onClick={handleStart} className="start-btn">Extort Selected Building</button>
                    <div style={{ color: 'var(--muted)' }}>{selectedDistrict?.name ?? 'No building selected'}</div>
                </div>

                <CrewAssignment onChange={setSelectedCrew} />

                <OperationHistory />

                <section className="ops">
                    {ops.map((op: any) => (
                        <div key={op.id} className="op">
                            <div className="op-name">{op.operationType}</div>
                            <Countdown end={op.endTimeUtc ?? op.end} />
                        </div>
                    ))}
                </section>
            </main>
        </div>
    )
}
