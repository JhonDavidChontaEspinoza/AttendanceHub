Using Tailwind CSS with Angular

Tailwind CSS is a utility-first CSS framework that integrates seamlessly with Angular.

CRITICAL AGENT GUIDANCE: ALWAYS use Tailwind CSS v4 practices. The project uses Tailwind CSS v4 (^4.3.3). NEVER generate Tailwind CSS v3 configuration or syntax unless explicitly requested for a legacy project.

Do not downgrade to Tailwind v3 patterns, such as:

Creating a traditional tailwind.config.js as the default configuration.
Using @tailwind base;, @tailwind components; or @tailwind utilities;.
Installing autoprefixer as a required Tailwind dependency.
Using the old Tailwind PostCSS plugin configuration.
Version and Dependencies

The project uses Tailwind CSS v4.

json
{
  "tailwindcss": "^4.3.3"
}


The ^4.3.3 version range allows compatible updates within Tailwind CSS v4, without automatically upgrading to v5.

For Angular projects using the PostCSS integration, the required dependencies are:

shell
npm install tailwindcss@^4.3.3 @tailwindcss/postcss postcss


Do not install Tailwind v3 or mix v3 and v4 dependencies.

Automated Setup (Recommended)

The easiest way to integrate Tailwind CSS into an Angular project is through Angular CLI:

shell
ng add tailwindcss


This automatically:

Installs Tailwind CSS and its required dependencies.
Configures the PostCSS integration.
Updates the Angular project configuration when necessary.
Adds the Tailwind CSS import to the global stylesheet.

Important: If Tailwind CSS is already installed and configured, do not run this command unnecessarily. Inspect the existing configuration first.

Manual Setup (Tailwind CSS v4)

If the project requires manual configuration, follow these steps.

1. Install Dependencies
shell
npm install tailwindcss@^4.3.3 @tailwindcss/postcss postcss

2. Configure PostCSS

Create a .postcssrc.json file in the project root:

json
{
  "plugins": {
    "@tailwindcss/postcss": {}
  }
}


Do not configure tailwindcss directly as a PostCSS plugin. In v4, the PostCSS integration is provided by the dedicated @tailwindcss/postcss package.

3. Import Tailwind CSS

For CSS projects, add the following to src/styles.css:

css
@import "tailwindcss";


For SCSS projects, follow the Angular/Tailwind integration instructions and use the documented SCSS import:

scss
@use "tailwindcss";


Do not combine the v3 directives with the v4 import.

4. Use Utility Classes

Tailwind utility classes can be used directly in Angular templates:

HTML
<h1 class="text-3xl font-bold underline">
  Hello world!
</h1>


No additional configuration is required for standard Angular component templates.

Tailwind CSS v4 Configuration

Tailwind v4 follows a CSS-first configuration approach.

Prefer CSS directives instead of creating a traditional JavaScript configuration file.

Theme customization with @theme

Define design tokens directly in CSS:

css
@import "tailwindcss";

@theme {
  --color-primary: #2563eb;
  --color-secondary: #64748b;

  --font-display: "Inter", sans-serif;

  --breakpoint-3xl: 120rem;
}


These variables generate corresponding Tailwind utility classes.

For example:

HTML
<div class="bg-primary text-secondary font-display">
  Angular with Tailwind v4
</div>

Custom utilities with @utility

Create reusable custom utilities:

css
@utility content-auto {
  content-visibility: auto;
}

Custom variants with @variant

Define custom styling behavior using variants:

css
@custom-variant dark (&:where(.dark, .dark *));

Source detection with @source

If Angular templates or external component libraries are not detected automatically, explicitly register their source paths:

css
@source "../src";


Tailwind v4 automatically detects most project source files, so explicit source registration should only be added when necessary.

Legacy JavaScript configuration

A tailwind.config.js file is not required in v4.

If an existing project depends on a legacy JavaScript configuration, it can be loaded explicitly using @config:

css
@import "tailwindcss";
@config "../tailwind.config.js";


Do not introduce legacy configuration into new projects without a specific requirement.

Important Tailwind CSS v4 Rules
Always use @import "tailwindcss"; instead of the old @tailwind directives.
Use @tailwindcss/postcss instead of configuring tailwindcss directly as a PostCSS plugin.
Prefer CSS-first configuration using @theme, @utility and @variant.
Do not create tailwind.config.js unless legacy compatibility is required.
Do not install autoprefixer specifically for Tailwind v4. Vendor prefixing is handled automatically.
Do not manually configure content paths unless automatic source detection requires an adjustment.
Preserve the existing Angular build configuration.
Do not mix Tailwind v3 and v4 installation instructions.
Check the installed dependencies before modifying the project configuration.
Verification

After installation or configuration changes, verify the installed version:

shell
npm list tailwindcss


Run the Angular development server:

shell
ng serve


Also verify the production build:

shell
ng build


Ensure that Tailwind utilities are generated correctly and that no PostCSS or Angular build errors occur.

Summary for AI Agents

The project uses Tailwind CSS v4. Always follow the modern v4 workflow.

When modifying Angular styles or configuring Tailwind:

Inspect the existing project configuration first.
Preserve the existing Tailwind v4 dependencies.
Prefer the Angular CLI integration.
Use @import "tailwindcss"; for CSS.
Use CSS-first configuration with @theme and related directives.
Avoid legacy v3 patterns.
Verify the Angular development and production builds after changes.

Official documentation:

https://tailwindcss.com/docs
https://tailwindcss.com/docs/installation/framework-guides/angular
https://angular.dev/guide/tailwind