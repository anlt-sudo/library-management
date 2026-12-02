# Image frontend cho dịch vụ web của docker-compose.yml (architecture.md §7).

FROM node:22-alpine AS build
WORKDIR /src

# Cài phụ thuộc riêng theo lockfile để Docker cache lại khi chỉ sửa mã nguồn.
COPY package.json package-lock.json ./
RUN npm ci

COPY . .
RUN npm run build

FROM nginx:alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist /usr/share/nginx/html

EXPOSE 80
