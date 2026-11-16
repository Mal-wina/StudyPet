# React + TypeScript + Vite

This template provides a minimal setup to get React working in Vite with HMR and some ESLint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Oxc](https://oxc.rs)
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/)

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the ESLint configuration

If you are developing a production application, we recommend updating the configuration to enable type-aware lint rules:

```js
export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      // Other configs...

      // Remove tseslint.configs.recommended and replace with this
      tseslint.configs.recommendedTypeChecked,
      // Alternatively, use this for stricter rules
      tseslint.configs.strictTypeChecked,
      // Optionally, add this for stylistic rules
      tseslint.configs.stylisticTypeChecked,

      // Other configs...
    ],
    languageOptions: {
      parserOptions: {
        project: ['./tsconfig.node.json', './tsconfig.app.json'],
        tsconfigRootDir: import.meta.dirname,
      },
      // other options...
    },
  },
])

```

You can also install [eslint-plugin-react-x](https://npmx.dev/package/eslint-plugin-react-x) and [eslint-plugin-react-dom](https://npmx.dev/package/eslint-plugin-react-dom) for React-specific lint rules:

```js
// eslint.config.js
import reactX from 'eslint-plugin-react-x'
import reactDom from 'eslint-plugin-react-dom'

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      // Other configs...
      // Enable lint rules for React
      reactX.configs['recommended-typescript'],
      // Enable lint rules for React DOM
      reactDom.configs.recommended,
    ],
    languageOptions: {
      parserOptions: {
        project: ['./tsconfig.node.json', './tsconfig.app.json'],
        tsconfigRootDir: import.meta.dirname,
      },
      // other options...
    },
  },
])

## Running the backend (API)

```bash
cd api
dotnet run
```

- The API starts at **http://localhost:5066**.
- The database (`StudyPetDatabase.db`) is created, migrated and seeded automatically on first run. No setup needed.
- Check that it works: open http://localhost:5066/health. You should see `healthy`.
- API description (development only): http://localhost:5066/openapi/v1.json

If your local database gets into a bad state, stop the API, delete `api/StudyPetDatabase.db*`, and run it again.

### Changing the database model

If you change a model in `api/Models`, create a migration and commit it:

```bash
cd api
dotnet tool restore
dotnet ef migrations add NameOfYourChange
```

The migration is applied automatically the next time the API starts.

## Running the frontend

```bash
cd studyPet
npm install
npm run dev
```

- Vite prints the address when it starts, usually **http://localhost:5173**. Open that in your browser.
- The frontend currently uses mock data, so you can run it without the API.

Other useful commands (run from `studyPet/`):

```bash
npm run lint     # check code style
npm run build    # type-check and build for production
```

## Running both

Use two terminals: one for `cd api` then `dotnet run`, and one for `cd studyPet` then `npm run dev`.

## Before opening a pull request

- Frontend: `npm run lint` and `npm run build` should pass.
- Backend: `dotnet build` in `api/` should pass.
- Do not commit `bin/`, `obj/`, `*.db` or `Logs/` (they are in `.gitignore`).

```
