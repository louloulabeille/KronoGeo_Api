using KronoGeo_Api.Models;
using NetTopologySuite.IO;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using System.Xml;

namespace KronoGeo_Api.Infrastructure.Applications.Gps
{
    public class ExportGPX
    {
        /// <summary>
        /// Method de création de la classe GpxFile pour l'exportation du fichier GPX
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        public static GpxFile? CreateExportFileGpx( LocalisationGroup group )
        {

            if (group.Localisations is null) return default;
            // -- création des points à partir des localisations
            var points = group.Localisations.Select(l => new GpxWaypoint(new GpxLongitude(l.Longitude), new GpxLatitude(l.Latitude), l.Altitude)
                .WithTimestampUtc(l.Timestamp.DateTime.ToUniversalTime()));

            var segment = new GpxTrackSegment( new ImmutableGpxWaypointTable(points), null);

            var track = new GpxTrack(
                name: $"{group.Name}", comment: null, description: null, source: "Kronogeo",
                links: default, number: null, classification: null, extensions: null,
                segments: ImmutableArray.Create(segment));

            var gpx = new GpxFile();
            gpx.Tracks.AddRange(ImmutableArray.Create(track).ToList() );
            gpx.Metadata = new GpxMetadata("KronoGeo");

            return gpx;
        }

        /// <summary>
        /// Method pour exporter un fichier gpx dans un fichier de sortie
        /// </summary>
        /// <param name="group"></param>
        /// <param name="path">Chemin du dossier de sortie</param>
        public static void ExportGpxFile(LocalisationGroup group, string path)
        {
            var gpxFile = CreateExportFileGpx(group);

            if (gpxFile is null) return;

            var file = $"{path}\\{group.Name}_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.gpx";

            using var writer = XmlWriter.Create(file, new XmlWriterSettings { Indent = true });
            gpxFile.WriteTo(writer, new GpxWriterSettings());
        }

    }
}
