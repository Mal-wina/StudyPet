import './Module.css'
import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { deleteModule, getModuleById } from './ModuleService';
import { deleteTask, submitAnswer } from '../moduletask/moduleTaskService';
import type { ModuleDetailDto } from '../types/module';
import { useAuth } from '../auth/AuthContext';

function ModuleDetails(){
    const { id } = useParams();
    const navigate = useNavigate();
    const { user } = useAuth();
    const isAdmin = user?.role === 'Admin';

    const [module, setModule] = useState<ModuleDetailDto | null>(null);
    const [error, setError] = useState<string | null>(null);

    const [answers, setAnswers] =
            useState<Record<number, number>>({});

    const [feedback, setFeedback] = 
            useState<Record<number, boolean>>({});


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

    const handleDeleteTask = async (taskId: number) => {
        const confirmed = window.confirm("Are you sure you want to delete this question?");

        if(!confirmed) return;

        try {
            await deleteTask(taskId);

            setModule((currentModule) => {
                if(!currentModule) return currentModule;

                return {
                    ...currentModule,
                    tasks: currentModule.tasks.filter(
                        task => task.id !== taskId
                    )
                };
            });

        } catch (error) {
            console.error(error);
            setError("Could not delete question.");
        }
    };
    

    const handleSubmit = async (
        e: React.FormEvent<HTMLFormElement>
    ) => {
        e.preventDefault();

        if (!module) return;

        const submittedAnswers = Object.entries(answers).map(
            ([taskId, optionId]) => ({
                taskId: Number(taskId),
                optionId: optionId
            })
        );

        if (submittedAnswers.length === 0) {
            setError("Select an answer first.");
            return;
        }
        
        try {
            const result = await submitAnswer({
                moduleId: module.id,
                answers: submittedAnswers
            });

            const newFeedback: Record<number, boolean> = {};

            result.results.forEach(result => {
                newFeedback[result.taskId] = result.isCorrect;
            });

            setFeedback(newFeedback);
            setError(null);
            // refreshes the navbar 
            navigate(`/modules/${module.id}`, { replace: true });

        } catch (error) {
            console.error(error);
            setError("Could not submit answers");
            
        }
        
    };

    if (error && !module) {
        return(
        <div className='module-message'>
         <p className="text-danger">{error}</p>
        </div>
        );
    }

    if (!module) {
        return (
        <div className='module-message'>
        <p>Loading module...</p>
    </div>
    );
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
                {isAdmin && (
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
                )}
            </div>

            {/* section with questions in each module */}
            
            <div className="task-section">
                <div className="task-title">
                    <h2>Questions</h2>

                    {/* add tasks */} {/* only for admin role */}
                {isAdmin && (
                    <Link to={`/modules/${module.id}/tasks/create`}
                            className='all-buttons'>
                            + Add Question
                    </Link>
                )}
                </div>
                
                {error && (
                    <p className='text-danger'>{error}</p>
                )}

                {module.tasks.length === 0 ? (
                    <p>This module has no tasks yet.</p>    
                ) : (

                    <form onSubmit={handleSubmit}>

                    <div className='task-list'>
                
                {/* section with feedback class for submitted answers */}

                        {module.tasks
                            .slice()
                            .sort(
                                (a,b) => a.sortOrder - b.sortOrder)
                            .map((task) => {

                                let feedbackClass= "";

                                if(feedback[task.id] === true) {
                                    feedbackClass = "question-correct";
                                }

                                if(feedback[task.id] === false) {
                                    feedbackClass = "question-incorrect";
                                }

                            {/* questions for quiz */ }

                            return(

                                <div className={`task-card ${feedbackClass}`} key={task.id}>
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
                                                        value={option.id}
                                                        checked={answers[task.id] === option.id}
                                                        onChange={() => setAnswers({
                                                                ...answers, [task.id]: option.id
                                                        })
                                                    }
                                                    />

                                                    <span className='option-letter'>
                                                        {letters[index] }
                                                    </span>

                                                    {option.text}
                                                </label>
                                        ))}
                                    </div>

                                    {feedback[task.id] !== undefined && (
                                        <p className='answer-feedback'>
                                            {feedback[task.id] ? "Correct Answer!" : "Incorrect answer."}
                                        </p>
                                    )}

                                    
                                  {isAdmin && (    
                                    <div className='task-card-buttons'>

                                        <Link to={`/moduletasks/${task.id}/edit`}
                                            className='task-button'>
                                                Edit
                                        </Link>

                                        <button type="button" onClick={() => handleDeleteTask(task.id)}
                                            className='task-button task-delete-button'>
                                                Delete
                                        </button>

                                    </div>
                                  )}
                                </div>
                            );
                        })}
                    </div>

              {!isAdmin && (      
                <div className='submit-quiz'>
                    <button className='all-buttons' type="submit">
                        Submit Answers
                    </button>
                </div>
              )}
        </form>
        )}

        </div>

    </section>

    );
}

export default ModuleDetails;