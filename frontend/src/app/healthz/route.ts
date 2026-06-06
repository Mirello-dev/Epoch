// Liveness endpoint for container orchestration. Kept outside /api so it is not
// caught by the /api/* proxy rewrite to the backend, and forced dynamic so it
// always reflects the running server rather than a build-time snapshot.
export const dynamic = "force-dynamic";

export function GET() {
  return Response.json({ status: "ok" });
}
