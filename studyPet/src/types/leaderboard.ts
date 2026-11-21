import type { PetType } from "./pet";

export interface leaderboardEntryDto{
    rank: number,
    petName: string,
    petType: PetType,
    weightGrams: number,
    ownerNickname: string,

}

export interface leaderboardPageDto {
    entries: leaderboardEntryDto[],
    currentPage: number,
    hasNextPage: boolean,
    totalPages: number,
}