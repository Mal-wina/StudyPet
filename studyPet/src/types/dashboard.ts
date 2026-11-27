export interface UserQuestDto {
    id: number;
    name: string;
    description: string;
    iconUrl: string;
    progress: number;
    targetValue: number;
    cointsGranted: number; // spelled this way in the API
    completedAt: string | null;
    claimedAt: string | null;
}