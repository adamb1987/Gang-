const API_BASE = (import.meta.env.VITE_API_BASE as string) || 'http://localhost:8080/api';

function authHeader() {
    const t = localStorage.getItem('token');
    return t ? { Authorization: `Bearer ${t}` } : {};
}

async function jsonFetch(path: string, opts: RequestInit = {}) {
    const headers: Record<string, string> = { 'Content-Type': 'application/json', ...authHeader() } as any;
    const res = await fetch(`${API_BASE}${path}`, {
        headers,
        ...opts,
    });
    if (res.status === 401) {
        // try refresh flow once
        const refresh = localStorage.getItem('refresh')
        if (refresh) {
            try {
                const r = await (await import('./api')).refreshToken(refresh)
                localStorage.setItem('token', r.token)
                localStorage.setItem('refresh', r.refresh)
                // retry original request with new token
                const headers2: Record<string, string> = { 'Content-Type': 'application/json', Authorization: `Bearer ${r.token}` } as any;
                const retry = await fetch(`${API_BASE}${path}`, { headers: headers2, ...opts })
                if (!retry.ok) throw new Error(`API error ${retry.status}`)
                return retry.json()
            } catch (e) {
                // fallthrough to error
            }
        }
    }
    if (!res.ok) throw new Error(`API error ${res.status}`);
    return res.json();
}

export function login(name: string) {
    return jsonFetch('/auth/login', { method: 'POST', body: JSON.stringify({ name }) });
}

export function refreshToken(refresh: string) {
    return jsonFetch('/auth/refresh', { method: 'POST', body: JSON.stringify({ refreshToken: refresh }) });
}

export function logout(refresh: string) {
    return jsonFetch('/auth/logout', { method: 'POST', body: JSON.stringify({ refreshToken: refresh }) });
}

export function createPlayer(name: string) {
    return jsonFetch('/players', { method: 'POST', body: JSON.stringify({ name }) });
}

export function getPlayer(id: string) {
    return jsonFetch(`/players/${id}`);
}

export function listDistricts() {
    return jsonFetch('/districts');
}

export function startOperation(req: { playerId: string; districtId: string; crewIds?: string[]; operationType?: string; durationSeconds?: number }) {
    return jsonFetch('/operations/start', { method: 'POST', body: JSON.stringify(req) });
}

export function getPendingOperations() {
    return jsonFetch('/operations/pending');
}

export function listCrewForPlayer() {
    return jsonFetch('/crew/player');
}

export function getOperationHistory() {
    return jsonFetch('/operations/history');
}
