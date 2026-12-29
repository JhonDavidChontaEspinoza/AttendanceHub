# syntax=docker/dockerfile:1

FROM node:24-alpine AS build

# Igualar versión de npm con package.json
RUN npm install -g npm@11.6.1

WORKDIR /app

COPY package*.json ./

# Verificar versiones
RUN node -v && npm -v

# Instalar dependencias
RUN npm ci

COPY . .

ARG BUILD_CONFIGURATION=production
# Build Angular
RUN npm run build -- --configuration ${BUILD_CONFIGURATION}

FROM nginx:alpine

COPY nginx.conf /etc/nginx/conf.d/default.conf

COPY --from=build /app/dist/system-ac/browser /usr/share/nginx/html

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]