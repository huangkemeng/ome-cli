$networks = docker network ls
$networkExists = $networks | Where-Object { $_ -like "*cs-network*" }
if(!$networkExists )
{
   docker network create cs-network
}
docker  container stop sj_client_api
docker  container rm sj_client_api
docker  image rm sj_client_api:latest
docker build --tag sj_client_api:latest .
docker run -id --name sj_client_api --restart=always  --network=cs-network  -p 6080:80 -p 6043:443  -e ASPNETCORE_ENVIRONMENT=Development sj_client_api:latest 