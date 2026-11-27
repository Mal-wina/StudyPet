import './ProfileIndex.css'
import { useEffect, useState } from 'react';
import { feedPet } from '../pet/PetService';
import { getPlayer } from './ProfileService';
import type { PlayerDto } from '../types/player';

function ProfileIndex(){

        const [player, setPlayer] = useState<PlayerDto | null>(null);

        const [feedError, setFeedError] = useState<string | null>(null);
        const [isFeeding, setIsFeeding] = useState(false);

        useEffect(() => {
            const loadPlayer = async () => {
                try {
                    const data = await getPlayer();
                    setPlayer(data);
                } catch (error) {
                    console.error(error)
                }
            };

            loadPlayer();
        }, []);

        const handleFeed = async (petId: number) => {
            setFeedError(null);
            setIsFeeding(true);

            try {
                await feedPet(petId);
                const updatedProfile = await getPlayer();
                setPlayer(updatedProfile);
            } catch (error) {
                setFeedError (
                    error instanceof Error
                        ? error.message : "Something went wrong."
                );
            } finally {
                setIsFeeding(false);
            }
        };

        if (!player) {
            return <p>Loading profile...</p>;
        }

        const pet = player.pet;

        return(
            <section className="profile">
                <h1>Profile</h1>

                <div className="profile-info">
                    <div className="profile-first-row">
                        <img src="/images/profile-picture-1.webp" className="player-picture" alt="Profile picture" />
                        <h2>Test user</h2>
                    </div>
                    
                    <div className="profile-second-row">
                        <div className="profile-pet">
                            <h3>Pet</h3>

                            <div className="profile-content">
                                {pet ? (
                                    <>
                                        <img src={`/images/${pet.petType}.png`}
                                            className='profile-pet-picture'
                                            alt={pet.petType}/>
                                        
                                        <h3>{pet.name} the {pet.petType}</h3> 
                                        
                                        <p>
                                            Weight:{" "}
                                            {(pet.weightGrams / 1000).toFixed(1)} kg
                                        </p>

                                        {feedError && (
                                            <p className='text-danger'>{feedError}</p>
                                        )}
                                        {/* feeding button */}

                                        <button type='button' className='all-buttons' 
                                            onClick={() => handleFeed(pet.id)}
                                            disabled={isFeeding}>
                                                Feed {pet.name}
                                            </button>

                                            <p className='feed-cost'>
                                                <i className='bi bi-coin'></i>
                                                {" "} Costs 10 coins
                                            </p>
                                    </>
                                ) : (
                                    <p>You don't have a pet. </p>
                                )} 

                                {/*@if (Model.Pet != null)
                                {
                                    <img src="/images/@(Model.Pet.PetType).png" className="profile-pet-picture" alt="User's pet" />

                                    <h3>@Model.Pet.Name the @Model.Pet.PetType</h3>
                                    <p>Weight: @((Model.Pet.WeightGrams / 1000.0).ToString("F1")) kg</p>
                                }
                                else
                                {
                                    <p>You don't have a pet yet!</p>
                                    <a asp-controller="Pet" asp-action="Create">
                                        <button type="submit" className="all-buttons">
                                            Create Pet
                                        </button>
                                    </a>
                                } */}
                                
                            </div>
                        </div>

                        <div className="profile-wallet">
                            <h3>Coins</h3>
                            <div className="profile-content">
                                <img src="/images/coins-sack.webp" className="profile-modules-picture" alt="Sack of coins" />
                                <p className="coins-number">30</p>
                                <p className="coins-text">COINS</p>
                            </div>
                        </div>

                        <div className="profile-modules">
                            <h3>Modules completed</h3>
                            <div className="profile-content">
                                <img src="/images/progress-books.webp" className="profile-modules-picture" alt="Books" />
                                <p className="modules-completed">5/9 Modules Completed</p>

                                <div className="profile-progress">
                                    <div className="profile-progress-bar" style={{width: 50}}></div>
                                </div>
                            </div>
                        </div>
                    </div>
                    </div>
                </section>
    )
};

export default ProfileIndex;

