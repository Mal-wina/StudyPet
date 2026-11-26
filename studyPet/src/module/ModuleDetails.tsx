import './Module.css'
import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { deleteModule, getModuleById } from './ModuleService';
import type { ModuleDetailDto } from '../types/module';

function ModuleDetails(){
    const { id } = useParams();
    const navigate = useNavigate();

    const [module, setModule] = useState<ModuleDetailDto | null>(null);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const loadModule = async () => {
            if (!id) return;

            try {
                const data = await getModuleById(Number(id));
                setModule(data);
            } catch (error) {
                console.error(error);
                setError("Could not load the module.");
            }
        };

        loadModule();
    }, [id]);

    const handleDelete = async () => {
        if (!id || !module) return;

        const confirmed = window.confirm(
            `Are you sure you want to delete ${module.name}?`
        );

        if (!confirmed) return;

        try {
            await deleteModule(Number(id));
            navigate("/modules");
        } catch (error) {
            console.error(error);
            setError("Could not delete the module.");
        }
    };

    if (error) {
        return <p className="text-danger">{error}</p>
    }

    if (!module) {
        return <p>Loading module...</p>
    }

    const letters = ["A. ", "B. ", "C. ", "D. "];

    return(
        <section className="module-details">

            <div className="module-header">
                <p className="module-number"> Module {module.id} </p>
                <h1>{module.name}</h1>

                {module.description && (
                    <p>{module.description}</p>
                )}
                <div className="admin-options">

                    <Link to={`/modules/${module.id}/edit`}
                        className="all-buttons">
                        Edit Module</Link>

                        <Link to="/modules/create"
                        className="all-buttons">
                        Add Module</Link>

                        <button type="button" className='all-buttons delete-button'
                                onClick={handleDelete}>
                            Delete Module
                        </button>
                </div>
            </div>

            {/* section with questions in each module */}
            
            <div className="task-section">
                <div className="task-title">
                    <h2>Questions</h2>
                </div>

                {module.tasks.length === 0 ? (
                    <p>This module has no tasks yet.</p>    
                ) : (
                    <div className='task-list'>

                        {module.tasks
                            .sort((a, b) => a.sortOrder - b.sortOrder)
                            .map((task) => (
                                
                                <div className='task-card' key={task.id}>
                                    <h3>Question {task.sortOrder}</h3>

                                    <p className='task-question'>
                                        {task.question}
                                    </p>

                                    <div className='task-options'>
                                        {task.options.map((option, index) => (
                                            <label className='task-option'
                                                key={option.id}>

                                                    <input type="radio"
                                                        name={`answer-${task.id}`}
                                                        value={option.id} />

                                                    <span className='option-letter'>
                                                        {letters[index] }
                                                    </span>

                                                    {option.text}
                                                </label>
                                        ))}
                                    </div>

                                    <div className='task-card-buttons'>
                                        <Link to={`/moduletasks/${task.id}/edit`}
                                            className='task-button'>
                                                Edit
                                        </Link>

                                        <Link to={`/moduletasks/${task.id}/delete`}
                                            className='task-button task-delete-button'>
                                                Delete
                                        </Link>
                                    </div>
                                </div>
                            ))}
                        </div>
                )}

            </div>

        </section>

    );
}

export default ModuleDetails;