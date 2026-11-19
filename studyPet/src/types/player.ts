import type { PetDto } from "./pet";

export interface PlayerDto{
    id: string;
    nickname: string;
    profilePicture: string;
    wallet: number;
    streak: number;
    longestStreak: number;

    pet: PetDto | null;

    completedModules: number;
    totalModules: number;

    /*public string Id { get; set; } = "";
    public string Nickname { get; set; } = "";
    public string ProfilePicture { get; set; } = "";
    public int Wallet { get; set; }
    public int Streak { get; set; }
    public int LongestStreak { get; set; }

    public PetDto? Pet { get; set; }

    public int CompletedModules { get; set; }
    public int TotalModules { get; set; }*/
}