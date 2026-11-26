import './Module.css'
import { Link } from "react-router-dom";
import { getAllModules } from './ModuleService';
import { useEffect, useState } from 'react';
import type { ModuleDto } from "../types/module";

export default function ModulePage() {
    const [modules, setModules] = useState<ModuleDto[]>([]);

    useEffect(() => {
        const loadModules = async () => {
            try {
                const data = await getAllModules();
                setModules(data);
            } catch (error) {
                console.error(error);
            }
        };

        loadModules();
    }, []);

    return(
    
            <section className="modules-page">
                    <div className="modules-page-header">
                        <h1>Modules</h1>
                    </div>

                    <div className="modules-grid">
                        {modules.map((module, index) => (
                            <Link
                                key={module.id}
                                to={`/modules/${module.id}`}
                                className="module-card"
                            >
                                <span className="module-number">
                                    {index + 1}
                                </span>

                                <i className="bi bi-code-slash"></i>

                                <p>{module.name}</p>
                            </Link>
                        ))}
                    </div>
                    
                </section>

    );
}
