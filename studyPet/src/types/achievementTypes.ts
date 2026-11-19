export const AchievementType = {
    Coins: "Coins",
    FeedCount: "FeedCount",
    TasksCompleted: "TasksCompleted",
    FirstTryCorrect: "FirstTryCorrect",
    ModulesCompleted: "ModulesCompleted",
    QuestsClaimed: "QuestsClaimed",
    Pet: "Pet",
    PetWeight: "PetWeight",
    StreakDays: "StreakDays"
} as const;

export type AchievementType = typeof AchievementType[keyof typeof AchievementType];