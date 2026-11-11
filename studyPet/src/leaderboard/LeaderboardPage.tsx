import "./LeaderboardPage.css";

interface LeaderboardPet {
    name: string;
    petType: string;
    weightGrams: number;
    nickname: string;
}

interface LeaderboardPageProps {
    pets: LeaderboardPet[];
    currentPage: number;
    totalPages: number;
    hasNextPage: boolean;
}

function LeaderboardPage({
    pets,
    currentPage,
    totalPages,
    hasNextPage
}: LeaderboardPageProps) {
    
    const startRank = (currentPage -1) * 8 + 1;

    return (
        <section className="leaderboard">

            {pets.map((pet, index) => {

                const rank = startRank + index;
        
                return(
                        <div className="leaderboard-tier" key={rank}>
                            <span className="leaderboard-rank">{rank}</span>
                            <img src={`/images/${pet.petType}.png`} className="leaderboard-image" alt={pet.petType} />
                            <span className="leaderboard-name"> {pet.name} 
                                <small> ({pet.nickname})</small>
                            </span>
                            <span className="leaderboard-weight">
                                {(pet.weightGrams / 1000.0).toFixed(1)} kg
                            </span>
                        </div>
                );
    })}

    <div className="leaderboard-pages">
       {currentPage > 1 && (
        <button className="all-buttons">
            Previous
        </button>
       )}

       {hasNextPage && (
            <button className="all-buttons">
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