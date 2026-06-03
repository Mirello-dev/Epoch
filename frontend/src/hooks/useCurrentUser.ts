"use client";

import { useQuery } from "@tanstack/react-query";
import { getCurrentUser } from "@/lib/auth";
import { ApiRequestError } from "@/lib/api";
import type { AuthUser } from "@/lib/types";

export function useCurrentUser() {
  return useQuery<AuthUser | null>({
    queryKey: ["currentUser"],
    queryFn: async () => {
      try {
        return await getCurrentUser();
      } catch (error) {
        if (error instanceof ApiRequestError && error.status === 401) {
          return null;
        }
        throw error;
      }
    },
    staleTime: 60_000,
  });
}
