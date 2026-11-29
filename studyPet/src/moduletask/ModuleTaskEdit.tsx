import './ModuleTask.css';
import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { getDifficulties, getTask, updateTask } from './moduleTaskService';
import type { difficultyDto, moduleTaskAdminDto } from '../types/moduleTask';

const letters = ['A', 'B', 'C', 'D'] as const;

// same rules and messages as BasicStudyPet
function validate(task: moduleTaskAdminDto){
    const errors: Record<string, string> = {};

    if (!task.question.trim()) errors.question = 'The question is required';
    if (task.difficultyId < 1) errors.difficultyId = 'Choose a difficulty';
    if (!Number.isInteger(task.sortOrder) || task.sortOrder < 1 || task.sortOrder > 100) {
        errors.sortOrder = 'Question number must be between 1 and 100';
    }
    letters.forEach(letter => {
        const field = `option${letter}` as const;
        if (!task[field].trim()) errors[field] = `Option ${letter} is required`;
    });
    if (!letters.includes(task.correctOption)) errors.correctOption = 'Choose the correct answer';

    return errors;
}

function ModuleTaskEdit(){
    const { id } = useParams();
    const navigate = useNavigate();

    const [task, setTask] = useState<moduleTaskAdminDto | null>(null);
    const [difficulties, setDifficulties] = useState<difficultyDto[]>([]);
    const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({});
    const [error, setError] = useState<string | null>(null);
    const [isSaving, setIsSaving] = useState(false);
    
    //so form is filled with text and difficulty when it opens
    useEffect(() => {
        const loadTask = async () => {
            if (!id) return;

            try {
                const taskData = await getTask(Number(id));
                const difficultyData = await getDifficulties();
                setTask(taskData);
                setDifficulties(difficultyData);
            } catch (error) {
                console.error(error);
                setError('Could not load the question.');
            }
        };

        loadTask();
    }, [id]);

    const handleChange = (
        e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>
    ) => {
        if (!task) return;

        const { name, value } = e.target;
        const isNumber = name === 'difficultyId' || name === 'sortOrder';
        setTask({ ...task, [name]: isNumber ? Number(value) : value });
    };

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        if (!task) return;

        const errors = validate(task);
        setFieldErrors(errors);
        if (Object.keys(errors).length > 0) return;

        setError(null);
        setIsSaving(true);
        try {
            await updateTask(task.id, task);
            navigate(`/modules/${task.moduleId}`);
        } catch (error) {
            console.error(error);
            setError('Failed to update task');
        } finally {
            setIsSaving(false);
        }
    };

    if (!task) {
        if (error) return <p className="text-danger">{error}</p>;
        return <p>Loading question...</p>;
    }

    return (
        <section className="admin-task-card">
            <h1>Edit Question</h1>

            <form onSubmit={handleSubmit} noValidate>
                {error && <div className="text-danger">{error}</div>}

                <div className="form-group">
                    <label htmlFor="question">Question</label>
                    <textarea id="question" name="question" value={task.question}
                        onChange={handleChange} maxLength={500} />
                    {fieldErrors.question && <span className="text-danger">{fieldErrors.question}</span>}
                </div>

                <div className="form-group">
                    <label htmlFor="difficultyId">Difficulty</label>
                    <select id="difficultyId" name="difficultyId" value={task.difficultyId}
                        onChange={handleChange}>
                        {difficulties.map(difficulty => (
                            <option key={difficulty.id} value={difficulty.id}>
                                {difficulty.difficultyLevel}
                            </option>
                        ))}
                    </select>
                    {fieldErrors.difficultyId && <span className="text-danger">{fieldErrors.difficultyId}</span>}
                </div>

                <div className="form-group">
                    <label htmlFor="sortOrder">Question Number</label>
                    <input id="sortOrder" name="sortOrder" type="number" value={task.sortOrder}
                        onChange={handleChange} />
                    {fieldErrors.sortOrder && <span className="text-danger">{fieldErrors.sortOrder}</span>}
                </div>

                {letters.map(letter => {
                    const field = `option${letter}` as const;
                    return (
                        <div className="form-group" key={letter}>
                            <label htmlFor={field}>{letter}.</label>
                            <input id={field} name={field} value={task[field]}
                                onChange={handleChange} maxLength={200} />
                            {fieldErrors[field] && <span className="text-danger">{fieldErrors[field]}</span>}
                        </div>
                    );
                })}

                <div className="form-group">
                    <label htmlFor="correctOption">Correct Answer</label>
                    <select id="correctOption" name="correctOption" value={task.correctOption}
                        onChange={handleChange}>
                        {letters.map(letter => (
                            <option key={letter} value={letter}>{letter}</option>
                        ))}
                    </select>
                    {fieldErrors.correctOption && <span className="text-danger">{fieldErrors.correctOption}</span>}
                </div>

                <div className="form-group">
                    <label htmlFor="explanation">Explanation</label>
                    <textarea id="explanation" name="explanation" value={task.explanation ?? ''}
                        onChange={handleChange} maxLength={1000} />
                </div>

                <button type="submit" className="all-buttons" disabled={isSaving}>
                    Save Changes
                </button>
            </form>
        </section>
    );
}

export default ModuleTaskEdit;