import { Container, getContainer } from "@cloudflare/containers";

export class DotnetContainer extends Container {
  // Port Kestrel listens on (see ASPNETCORE_URLS in Dockerfile)
  defaultPort = 8080;
  // Stop the container after 10 minutes without requests
  sleepAfter = "10m";
}

interface Env {
  DOTNET_CONTAINER: DurableObjectNamespace<DotnetContainer>;
}

export default {
  async fetch(request: Request, env: Env): Promise<Response> {
    // A single shared instance. Use getContainer(env.DOTNET_CONTAINER, "some-id")
    // to route to a specific instance instead.
    return getContainer(env.DOTNET_CONTAINER).fetch(request);
  },
};
