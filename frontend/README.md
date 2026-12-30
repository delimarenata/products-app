# Products Web

Setup and run instructions are in the [root README](../README.md).

## Structure

- `core/`: application-wide configuration (API URL).
- `features/products/data/`: models and API service.
- `features/products/product-table/`: product list and stock actions.
- `features/products/product-form/`: create and edit form.
- `features/products/products-page/`: page that connects data and components.

## Conventions

Standalone components, signals, `httpResource`, reactive forms, mobile-first SCSS and BEM.

The API URL is set in `src/app/core/api-url.ts`.
