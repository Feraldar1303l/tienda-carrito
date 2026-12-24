FROM node:24-alpine AS build
WORKDIR /app
COPY src/Frontend/AngularApp/package.json src/Frontend/AngularApp/package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY src/Frontend/AngularApp/ ./
RUN npm run build

FROM nginxinc/nginx-unprivileged:1.29-alpine
COPY docker/frontend/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/gestion-tiendas/browser /usr/share/nginx/html
EXPOSE 8080
