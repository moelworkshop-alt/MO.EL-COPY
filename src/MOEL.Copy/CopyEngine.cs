using System.IO;
namespace MOEL.Copy;
public static class CopyEngine
{
 public static void Copy(string source,string destination,Action<int> progress)
 {
  var name=Path.GetFileName(source.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar)); var target=Path.Combine(destination,name);
  if(File.Exists(source)){Directory.CreateDirectory(destination);File.Copy(source,target,true);progress(100);return;}
  if(!Directory.Exists(source))throw new FileNotFoundException("Source not found",source);
  var files=Directory.GetFiles(source,"*",SearchOption.AllDirectories);var total=Math.Max(1,files.Length);
  for(var i=0;i<files.Length;i++){var relative=Path.GetRelativePath(source,files[i]);var output=Path.Combine(target,relative);Directory.CreateDirectory(Path.GetDirectoryName(output)!);File.Copy(files[i],output,true);progress((i+1)*100/total);}
  if(files.Length==0){Directory.CreateDirectory(target);progress(100);}
 }
}
