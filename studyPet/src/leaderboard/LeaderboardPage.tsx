import './LeaderboardPage.css';
import { useEffect, useState } from 'react';
import { getLeaderboard } from './LeaderboardService';
import type { leaderboardPageDto } from '../types/leaderboard';

function LeaderboardPage(){
    const [leaderboard, setLeaderboard] = useState<leaderboardPageDto | null>(null);
    const [page, setPage] = useState(1);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const loadLeaderboard = async () => {
            try {
                const data = await getLeaderboard(page);
                setLeaderboard(data);
                setError(null);
            } catch (error) {
                console.error(error);
                setError('Could not load the leaderboard.');
            }
        };

        loadLeaderboard();
    }, [page]);

    if (!leaderboard) {
        if (error) return <p className="text-danger">{error}</p>;
        return <p>Loading leaderboard...</p>;
    }

    const { entries, currentPage, totalPages, hasNextPage } = leaderboard;

    return (
        <section className="leaderboard">
            {error && <p className="text-danger">{error}</p>}
            {entries.length === 0 && <p>No pets yet.</p>}

            {entries.map(entry => (
                <div className="leaderboard-tier" key={entry.rank}>
                    <span className="leaderboard-rank">{entry.rank}</span>
                    <img src={`/images/${entry.petType}.png`} className="leaderboard-image" alt={entry.petType} />
                    <span className="leaderboard-name">
                        {entry.petName} <small>({entry.ownerNickname})</small>
                    </span>
                    <span className="leaderboard-weight">
                        {(entry.weightGrams / 1000).toFixed(1)} kg
                    </span>
                </div>
            ))}

            <div className="leaderboard-pages">
                {currentPage > 1 && (
                    <button type="button" className="all-buttons"
                        onClick={() => setPage(currentPage - 1)}>
                        Previous
                    </button>
                )}

                {hasNextPage && (
                    <button type="button" className="all-buttons"
                        onClick={() => setPage(currentPage + 1)}>
                        Next
                    </button>
                )}
            </div>

            <span className="page-info">
                Page {currentPage} of {totalPages}
            </span>
        </section>
    );
}

export default LeaderboardPage;