import React from 'react'

export default function MapView({ districts, onSelect, selectedId }: { districts: any[], onSelect: (d: any) => void, selectedId?: string | null }) {
    // Render a simple grid of district tiles to simulate a map
    return (
        <section style={{ margin: '12px 0' }}>
            <div style={{ color: 'var(--muted)', marginBottom: 8 }}>Map • select a building</div>
            <div className="map-grid">
                {districts.map(d => (
                    <div key={d.id} className={`map-tile ${selectedId === d.id ? 'selected' : ''}`} onClick={() => onSelect(d)}>
                        <div className="tile-name">{d.name}</div>
                        <div className="tile-info">Income {d.incomePotential ?? d.income ?? 0}</div>
                    </div>
                ))}
            </div>
        </section>
    )
}
