import './Module.css'
import { useState } from "react";
import { useNavigate } from 'react-router-dom';
import { createModule } from "./ModuleService";

function ModuleCreate(){
    const navigate = useNavigate();

    const [name, setName] = useState("");
    const [description, setDescription] = useState("");
    const [error, setError] = useState<string | null>(null);

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();

        if (!name.trim()) {
            setError("Name is required.");
            return;
        }

        try {
            await createModule({
                name: name,
                description: description || null
            });

            navigate("/modules");
        } catch (error) {
            console.error(error);
            setError("Could not create module");
        }
    };


    return(

        <section className="admin-module">
            <h1>Add Module</h1>

            {error && (
                <p className="text-danger">{error}</p>
            )}

            <form onSubmit={handleSubmit} className="admin-module-form">
                
                <div>
                    <label htmlFor="module-name">Name</label>
                    <input id="module-name" type="text" value={name}
                            onChange={(e) => setName(e.target.value)} 
                    />
                </div>
                <div>
                    <label htmlFor="module-description">Description</label>
                    <textarea id="module-description" value={description}
                            onChange={(e) => setDescription(e.target.value)} 
                    />
                </div>

                <div className="admin-buttons">
                    <button type="submit" className="all-buttons">
                        Create Module
                    </button>

                    <button type="button" className="all-buttons"
                            onClick={() => navigate("/modules")}>
                        Cancel
                    </button>
                </div>
            </form>
        </section>

    );
}

export default ModuleCreate;