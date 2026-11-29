import "./AchievementsIndex.css"
import { useEffect, useState } from "react";
import { getAchievements } from "./AchievementService";
import type { AchievementDto } from "../types/achievement";

type StatusFilter = "All" | "Unlocked" | "Locked";

const typeFilters = [
        { value: "StreakDays", label: "Streak"},
        { value: "FeedCount", label: "Feed Count"},
        { value: "QuestsClaimed", label: "Daily Quests"},
        { value: "ModulesCompleted", label: "Modules"},
        { value: "FirstTryCorrect", label: "First Try"},
        { value: "TasksCompleted", label: "Tasks Completed"}
];

function AchievementsIndex(){
        const [achievements, setAchievements] = useState<AchievementDto[]>([]);
        const [loading, setLoading] = useState(true);
        const [error, setError] = useState<string | null>(null);

        const [search, setSearch] = useState("");
        const [status, setStatus] = useState<StatusFilter>("All");
        const [type, setType] = useState<string | null>(null);

        useEffect(() => {
                getAchievements()
                        .then(setAchievements)
                        .catch((err) => setError(err instanceof Error ? err.message : "Something went wrong"))
                        .finally(() => setLoading(false));
        }, []);

        if (loading) return <p>Loading achievements...</p>;
        if (error) return <p className="text-danger">{error}</p>;

        const filtered = achievements.filter((a) => {
                const matchesSearch =
                        a.name.toLowerCase().includes(search.toLowerCase()) ||
                        (a.description ?? "").toLowerCase().includes(search.toLowerCase());
                const matchesStatus =
                        status === "All" ||
                        (status === "Unlocked" ? a.isUnlocked : !a.isUnlocked);
                const matchesType = type === null || a.achievementType === type;
                return matchesSearch && matchesStatus && matchesType;
        })
        
        const unlockedCount = achievements.filter((a) => a.isUnlocked).length;

    
    return(
        
    <section className="achievements-page">
            <div className="achievements-top">
                    <h1>Achievements</h1>
            </div>

            <div className="achievement-controls">
                <input 
                        type="text"
                        className="achievement-search"
                        placeholder="Search achievements..."
                        value={search}
                        onChange={(e) => setSearch(e.target.value)}
                        />
                
                <div className="achievement-filters">
                        {(["All", "Unlocked", "Locked"] as StatusFilter[]).map((s) => (
                                <button
                                        key={s}
                                        type="button"
                                        className={`filter-button ${status === s && type === null ? "active" : ""}`}
                                        onClick={() => {setStatus(s); setType(null); }}
                                        >{s}</button>
                        ))}
                
                {typeFilters.map((t) => (
                        <button
                                key={t.value}
                                type="button"
                                className={`filter-button ${type === t.value ? "active" : ""}`}
                                onClick={() => setType(type === t.value ? null : t.value)}
                                >
                                        {t.label}
                                </button>
                ))}
                </div>

                <div className="achievements-summary">
                        <p>{unlockedCount} / {achievements.length} unlocked</p>
                </div>
        </div>

        <div className="achievement-grid">
                {filtered.length === 0 ? (
                        <p>No achievements match your search.</p>
                ) : (
                        filtered.map((a) => (
                                <div
                                        key={a.id}
                                        className={`achievements-card ${a.isUnlocked ? "" : "locked"}`} 
                                >
                                        <img src={a.imgUrl} className="achivement-image" alt={a.name} />
                                        <h2>{a.name}</h2>
                                        <p>{a.description}</p>
                                        <span className="achievement-status">
                                                {a.isUnlocked ? "Unlocked" : "Locked"}
                                        </span>
                                </div>
                        ))
                )}
        </div>
</section>
        
    );
};

export default AchievementsIndex;