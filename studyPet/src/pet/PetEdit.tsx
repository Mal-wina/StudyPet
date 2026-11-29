import './pet.css'
import { useNavigate } from 'react-router-dom';
import { useState, useEffect } from 'react';
import { getCurrentPet, petTypeName, updatePet } from './PetService';
import { type PetDto } from '../types/pet';

function PetEdit(){

    const [pet, setPet] = useState<PetDto | null>(null);
    const [name, setName] = useState<string>(pet?.name ?? '')
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);
    const navigate = useNavigate();

    useEffect(() => {
    getCurrentPet()
    .then((data) => { setPet(data);
                    setName(data?.name ?? '');
    })
    .catch((err) => setError(err instanceof Error ? err.message : 'Something went wrong'))
    .finally(() => setLoading(false));
}, []);

    if (loading) return <p>Loading...</p>;
    if (error) return <p className="text-danger">{error}</p>;
    if (!pet) return <p>You don't have a pet yet</p>;

    const handleSubmit: React.ComponentProps<'form'>['onSubmit'] = async (e) => {
        e.preventDefault();
        const updatedPet = { ...pet, name }; // copy pet, replace name
    
        const trimmed = name.trim();
        if (!trimmed) return setError('Give your pet a name.');
    
        setLoading(true);
        setError(null);
    
        try {
            await updatePet(pet.id, updatedPet);
            navigate('/pet');
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Something went wrong.');
        } finally {
            setLoading(false);
        }
    }

    return(
    <section className="pet-page">
    

    <div className="pet-card">
        <h1>Edit your pet</h1>
        <img src={`/images/${petTypeName(pet.petType)}.png`} className="profile-pet-picture" alt={`${petTypeName(pet.petType)}`} />
        <h2>Owl</h2>
    

        <form onSubmit={handleSubmit} method="post">
            <div asp-validation-summary="ModelOnly" className="text-danger"></div>

            <input type="hidden" asp-for="Id" />
            <div className="form-group">
                <label htmlFor="name">Pet name</label>
                <input id="name"
                       value={name}
                       onChange={(e) => setName(e.target.value)} />
                <span asp-validation-for="Name"></span>
            </div>

            <button type="submit" className="all-buttons" disabled={loading}>
                Save Changes
            </button>
        </form>
    </div>
</section>

    )
};

export default PetEdit;
