import './pet.css'
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import './pet.css';

const PET_TYPES = ['Owl', 'Wolf', 'Bunny', 'Fox'];
const API_URL = 'http://localhost:5173/api/pet';

function PetCreate(){
    const [name, setName] = useState('');
    const [petType, setPetType] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault(); // stop the browser from doing a normal form post

    if (!petType) return setError('Choose a pet.');
    if (!name.trim()) return setError('Give your pet a name.');

    setLoading(true);
    setError(null);

    try {
        const response = await fetch(`${API_URL}/create`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'include', // sends the login cookie (see step 3)
        body: JSON.stringify({ name, petType }),
        });

        if (!response.ok) {
        const message = await response.text();
        throw new Error(message || `Request failed (${response.status})`);
        }

        const createdPet = await response.json();
        console.log('Created:', createdPet);
        navigate('/pet'); // wherever the pet page lives
    } catch (err) {
        setError(err instanceof Error ? err.message : 'Something went wrong.');
    } finally {
        setLoading(false);
    }
};

return(
    <section className="pet-page">
      <section className="pet-card">
        <h1>Create Pet</h1>
        <form onSubmit={handleSubmit}>
          {error && <div className="text-danger">{error}</div>}

          <div className="pet-selection">
            {PET_TYPES.map((type) => (
              <label key={type} className="pet-choice">
                <input
                  type="radio"
                  name="petType"
                  value={type}
                  checked={petType === type}
                  onChange={(e) => setPetType(e.target.value)}
                />
                <img src={`/images/${type}.png`} className="pet-picture" alt={type} />
              </label>
            ))}
          </div>

          <div className="form-group">
            <label htmlFor="name">Name your pet</label>
            <input
              id="name"
              value={name}
              onChange={(e) => setName(e.target.value)}
              placeholder="Enter a name"
            />
          </div>

          <button type="submit" className="all-buttons" disabled={loading}>
            {loading ? 'Creating...' : 'Create Pet'}
          </button>
        </form>
      </section>
    </section>
  );
}


export default PetCreate;