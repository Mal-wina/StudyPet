import './Module.css'
import  React, { useEffect, useState} from "react";
import { useNavigate, useParams } from 'react-router-dom';
import { getModuleById, updateModule } from './ModuleService';

function ModuleEdit(){
    const { id } = useParams();
    const navigate = useNavigate();

    const [name, setName] = useState("");
    const [description, setDescription] = useState("");
    const [error, setError ] = useState<string | null>(null);

    useEffect(() => {
        const loadModule = async () => {
            if(!id) return;

            try {
                const module = await getModuleById(Number(id));

                setName(module.name);
                setDescription(module.description ?? "");
            } catch (error) {
                console.error(error);
                setError("Could not load module.");
            }
        };

        loadModule();
    }, [id]);
    
    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();

        if (!id) return;

        if (!name.trim()) {
            setError("Name is required.");
            return;
        }

        try {
            await updateModule(Number(id), {
                name: name,
                description: description || null
            });

            navigate(`/modles/${id}`);
        } catch (error) {
            console.error(error);
            setError("Could not update the module.");
        }
    };


    return(

        <section className="admin-module">
            <h1>Edit Module</h1>

            <form onSubmit={handleSubmit} className="admin-module-form">

                {error && (
                    <div className="text-danger">{error}</div>
                )}

                <div>
                    <label htmlFor="module-name">
                        Name
                    </label>

                    <input id="module-name" type="text" value={name} 
                            onChange={(e => setName(e.target.validationMessage))}
                    />
                </div>

                <div>
                    <label htmlFor="module-description">
                        Description
                    </label>

                    <textarea id="module-description" value={description}
                            onChange={(e) => setDescription(e.target.value)}
                    />
                </div>

                <div className="admin-buttons">
                    <button type="submit" className="all-buttons">
                        Save Changes
                    </button>

                    <button type="button" className="all-buttons"
                            onClick={() => navigate(`/modules/${id}`)}>
                        Cancel
                    </button>
                </div>
            </form>
        </section>



    );
}

export default ModuleEdit;