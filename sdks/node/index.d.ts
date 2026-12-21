export declare const SDK_VERSION: string;

export interface MatchOptions {
  multiline?: boolean;
  steps?: number;
}

export declare class RegexError extends Error {}

export declare class RegexClient {
  constructor(binaryPath?: string);
  binary: string;
  version(): string;
  help(): string;
  licenses(): string;
  demo(): string;
  docs(section?: string, listSections?: boolean): string;
  isMatch(pattern: string, text: string, opts?: MatchOptions): boolean;
  find(pattern: string, text: string, opts?: MatchOptions): [number, number] | null;
  findAll(pattern: string, text: string, opts?: MatchOptions): Array<[number, number]>;
}

export declare function getBinary(): string;
