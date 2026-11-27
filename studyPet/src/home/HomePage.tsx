import './HomePage.css';
import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { claimQuest, getDailyQuests } from './HomeService';
import { getAchievements } from '../achievements/AchievementService';
import { getLeaderboard } from '../leaderboard/LeaderboardService';
import { getAllModules } from '../module/ModuleService';
import { feedPet } from '../pet/PetService';
import { getPlayer } from '../profile/ProfileService';
import type { AchievementDto } from '../types/achievement';
import type { UserQuestDto } from '../types/dashboard';
import type { leaderboardEntryDto } from '../types/leaderboard';
import type { ModuleDto } from '../types/module';
import type { PlayerDto } from '../types/player';

function HomePage(){
    const [player, setPlayer] = useState<PlayerDto | null>(null);
    const [modules, setModules] = useState<ModuleDto[]>([]);
    const [leaders, setLeaders] = useState<leaderboardEntryDto[]>([]);
    const [achievements, setAchievements] = useState<AchievementDto[]>([]);
    const [quests, setQuests] = useState<UserQuestDto[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [feedError, setFeedError] = useState<string | null>(null);
    const [claimError, setClaimError] = useState<string | null>(null);
    const [isFeeding, setIsFeeding] = useState(false);
    const [isClaiming, setIsClaiming] = useState(false);
    const [reload, setReload] = useState(0);

    useEffect(() => {
        let cancelled = false;

        const loadDashboard = async () => {
            try {
                const playerData = await getPlayer();
                const moduleData = await getAllModules();
                const leaderboardData = await getLeaderboard();
                const achievementData = await getAchievements();

                // stops the first of React's two development runs from also requesting quests
                if (cancelled) return;
                const questData = await getDailyQuests();

                setPlayer(playerData);
                setModules(moduleData);
                setLeaders(leaderboardData.entries.slice(0, 4));
                setAchievements(achievementData.filter(a => a.isUnlocked).slice(0, 2));
                setQuests(questData);
            } catch (error) {
                console.error(error);
                setError('Could not load the dashboard.');
            }
        };

        loadDashboard();

        return () => {
            cancelled = true;
        };
    }, [reload]);

    const handleFeed = async (petId: number) => {
        setFeedError(null);
        setIsFeeding(true);
        try {
            await feedPet(petId);
            setReload(count => count + 1);
        } catch (err) {
            setFeedError(err instanceof Error ? err.message : 'Something went wrong.');
        } finally {
            setIsFeeding(false);
        }
    };

    const handleClaim = async (userQuestId: number) => {
        setClaimError(null);
        setIsClaiming(true);
        try {
            await claimQuest(userQuestId);
            setReload(count => count + 1);
        } catch (err) {
            setClaimError(err instanceof Error ? err.message : 'Something went wrong.');
        } finally {
            setIsClaiming(false);
        }
    };

    if (!player) {
        if (error) return <p className="text-danger">{error}</p>;
        return <p>Loading...</p>;
    }

    const { pet, wallet, completedModules, totalModules } = player;
    const progressPercent = totalModules > 0 ? (completedModules / totalModules) * 100 : 0;

    return (
        <section className="dashboard">
            {error && <p className="text-danger">{error}</p>}

            <section className="module-journey">
                <div className="module-header">
                    <h2>Module Journey</h2>
                </div>

                <div className="modules">
                    {modules.map((module, index) => (
                        <Link key={module.id} to={`/modules/${module.id}`} className="module-card">
                            <span className="module-number">{index + 1}</span>
                            <i className="bi bi-code-slash"></i>
                            <p>Module</p>
                        </Link>
                    ))}
                </div>

                <div className="module-picture">
                    <img src="/images/module-wolf.png" alt="Picture of wolf and a castle" />
                </div>
            </section>

            <section className="dashboard-top-row">
                <section className="pet-main-page">
                    {pet ? (
                        <>
                            <img src={`/images/${pet.petType}.png`} className="pet-image" alt={pet.petType} />
                            <h2>{pet.name} the {pet.petType}</h2>
                            <p className="pet-weight">Weight: {(pet.weightGrams / 1000.0).toFixed(1)} kg</p>
                            <p className="available-coins">
                                <i className="bi bi-wallet2"></i> {wallet} coins
                            </p>
                            {feedError && <p role="alert">{feedError}</p>}
                            <button type="button" className="all-buttons"
                                onClick={() => handleFeed(pet.id)} disabled={isFeeding}>
                                Feed {pet.name}
                            </button>
                            <p className="feed-cost">
                                <i className="bi bi-coin"></i> Costs 10 coins
                            </p>
                        </>
                    ) : (
                        <>
                            <h2>You don't have a pet yet!</h2>
                            <Link to="/pet/create" className="all-buttons">Create Pet</Link>
                        </>
                    )}
                </section>

                <section className="leaderboard-dashboard">
                    <h2>Leaderboard</h2>
                    {leaders.map(entry => (
                        <div key={entry.rank} className="leaderboard-row">
                            <span className="rank">{entry.rank}.</span>
                            <span className="pet-name">
                                {entry.petName} <small>({entry.ownerNickname})</small>
                            </span>
                            <span className="pet-weight-rank">{(entry.weightGrams / 1000.0).toFixed(1)} kg</span>
                        </div>
                    ))}
                    <Link to="/leaderboard" className="all-buttons">View more...</Link>
                </section>
            </section>

            <section className="dashboard-bottom-row">
                <section className="daily-quests-dashboard">
                    <h2>Daily Quests</h2>
                    {claimError && <p role="alert">{claimError}</p>}
                    {quests.length === 0 && <p>No quests today</p>}

                    {quests.map(quest => (
                        <div key={quest.id} className="quest-item">
                            <img src={quest.iconUrl} className="quest-picture" alt="quest-picture" />
                            <div className="quest-info">
                                <p className="quest-title">{quest.name}</p>
                                <p>{quest.description}</p>
                                {!quest.completedAt && (
                                    <p className="quest-progress">{quest.progress} / {quest.targetValue} done</p>
                                )}
                                {quest.completedAt && !quest.claimedAt && (
                                    <p className="quest-progress">Completed!</p>
                                )}
                                {quest.claimedAt && (
                                    <p className="quest-reward">Earned {quest.cointsGranted} coins!</p>
                                )}
                            </div>
                            {!quest.completedAt && (
                                <span className="quest-reward">
                                    +{quest.cointsGranted} <i className="bi bi-coin"></i>
                                </span>
                            )}
                            {quest.completedAt && !quest.claimedAt && (
                                <button type="button" className="quest-reward"
                                    onClick={() => handleClaim(quest.id)} disabled={isClaiming}>
                                    Claim {quest.cointsGranted} coins <i className="bi bi-coin"></i>
                                </button>
                            )}
                        </div>
                    ))}
                </section>

                <section className="progress-dashboard">
                    <h2>Progress in Your Journey</h2>
                    <img src="/images/progress-books.webp" className="progress-picture" alt="A picture of books" />
                    <p>{completedModules}/{totalModules} Modules Completed</p>
                    <div className="player-progress">
                        <div className="progress-bar" style={{ width: `${progressPercent}%` }}></div>
                    </div>
                </section>

                <section className="achievements-dashboard">
                    <h2>Achievements</h2>
                    {achievements.length > 0 ? (
                        <div className="achievement-list">
                            {achievements.map(achievement => (
                                <div key={achievement.id} className="achievement-card">
                                    <img src={achievement.imgUrl} className="achievement-image"
                                        alt={achievement.name} />
                                    <h3>{achievement.name}</h3>
                                </div>
                            ))}
                        </div>
                    ) : (
                        <p>No achievements yet</p>
                    )}
                    <div className="achievement-button">
                        <Link to="/achievements" className="all-buttons">View more...</Link>
                    </div>
                </section>
            </section>
        </section>
    );
}

export default HomePage;