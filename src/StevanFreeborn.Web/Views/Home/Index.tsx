"use server";

import type { ViewProps } from "dotnet:rendering";

interface HomeModel {
  dotNetMajorVersion: number;
  baseUrl: string;
  assetVersion: string;
}

export const head = (model: HomeModel) => ({
  title: "Stevan Freeborn | Software Engineer, Husband, & Dad",
  meta: [
    {
      name: "description",
      content:
        "Software engineer building practical .NET tools and self-hosted apps. Husband, dad, lifter, and coffee enthusiast. Start with my journal, resume, or links.",
    },
    {
      property: "og:title",
      content: "Stevan Freeborn | Software Engineer, Husband, & Dad",
    },
    {
      property: "og:description",
      content:
        "Software engineer building practical .NET tools and self-hosted apps. Husband, dad, lifter, and coffee enthusiast. Start with my journal, resume, or links.",
    },
    { property: "og:type", content: "website" },
    { property: "og:url", content: `${model.baseUrl}/` },
    { property: "og:site_name", content: "Stevan Freeborn" },
    {
      property: "og:image",
      content: `${model.baseUrl}/og-image.png?v=${model.assetVersion}`,
    },
    { property: "og:image:width", content: "1200" },
    { property: "og:image:height", content: "630" },
    { property: "og:image:type", content: "image/png" },
    {
      property: "og:image:alt",
      content: "Stevan Freeborn | Software Engineer, Husband, & Dad",
    },
    { name: "twitter:card", content: "summary_large_image" },
    {
      name: "twitter:title",
      content: "Stevan Freeborn | Software Engineer, Husband, & Dad",
    },
    {
      name: "twitter:description",
      content:
        "Software engineer building practical .NET tools and self-hosted apps. Husband, dad, lifter, and coffee enthusiast. Start with my journal, resume, or links.",
    },
    {
      name: "twitter:image",
      content: `${model.baseUrl}/og-image.png?v=${model.assetVersion}`,
    },
  ],
  links: [
    {
      rel: "canonical",
      href: `${model.baseUrl}/`,
    },
    {
      rel: "stylesheet",
      href: `/index.css?v=${model.assetVersion}`,
    },
    {
      rel: "shortcut icon",
      href: `/favicon.ico?v=${model.assetVersion}`,
      type: "image/x-icon",
    },
  ],
});

export default function Index({ model }: ViewProps<HomeModel>) {
  return (
    <>
      <div class="page">
        <header class="site-header">
          <div>
            <h1 class="site-title">stevan freeborn</h1>
            <p class="site-subtitle">
              using{" "}
              <a
                href="https://dotnet.microsoft.com/"
                target="_blank"
                rel="noreferrer"
              >
                .NET {model.dotNetMajorVersion}
              </a>
            </p>
          </div>

          <img
            src="https://github.com/StevanFreeborn.png"
            alt="Stevan Freeborn"
            class="avatar"
          />
        </header>

        <main>
          <section class="bio">
            <p>Hi, I’m Stevan.</p>

            <p>
              I’m a software engineer who likes building practical tools,
              writing C# and TypeScript, and shipping things that last.
            </p>

            <p>
              Outside of work, I’m a husband and dad who spends his free time
              lifting weights, tinkering with self-hosted projects, and drinking
              way too much coffee.
            </p>

            <p>
              If you want to see what I’m thinking about or working on, start
              with my journal, or head over to my links page for everything
              else.
            </p>
          </section>

          <section class="start-here" aria-labelledby="start-here-heading">
            <h2 id="start-here-heading" class="section-heading">
              start here
            </h2>

            <ul class="link-list">
              <li>
                <a class="link-row" href="https://blog.stevanfreeborn.com/">
                  <span class="link-name">
                    <span class="link-arrow" aria-hidden="true">
                      →
                    </span>
                    journal
                  </span>
                  <span class="link-desc">
                    thoughts on software, life, and everything in between
                  </span>
                </a>
              </li>

              <li>
                <a class="link-row" href="https://resume.stevanfreeborn.com/">
                  <span class="link-name">
                    <span class="link-arrow" aria-hidden="true">
                      →
                    </span>
                    resume
                  </span>
                  <span class="link-desc">work history &amp; formats</span>
                </a>
              </li>

              <li>
                <a class="link-row" href="https://links.stevanfreeborn.com/">
                  <span class="link-name">
                    <span class="link-arrow" aria-hidden="true">
                      →
                    </span>
                    links
                  </span>
                  <span class="link-desc">
                    social, videos, podcasts, &amp; more
                  </span>
                </a>
              </li>
            </ul>
          </section>
        </main>

        <footer class="site-footer">
          <a
            href="https://github.com/StevanFreeborn/stevanfreeborn.com"
            target="_blank"
            rel="noreferrer"
          >
            Code
          </a>
          <span aria-hidden="true">·</span>
          <a href="mailto:stevan.freeborn@gmail.com">Email</a>
        </footer>
      </div>

      <script
        async
        defer
        src="https://scripts.simpleanalyticscdn.com/latest.js"
      ></script>
      <noscript>
        <img
          src="https://queue.simpleanalyticscdn.com/noscript.gif"
          alt=""
          referrerpolicy="no-referrer-when-downgrade"
        />
      </noscript>
    </>
  );
}
