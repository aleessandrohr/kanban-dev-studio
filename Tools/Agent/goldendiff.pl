#!/usr/bin/perl
# Compara dois diretórios de golden master: lista quais campos mudaram. Números, booleanos e a ordem dos
# eventos têm de ser iguais; só texto pode mudar (ADR-0081).
use strict; use warnings;
my ($old, $new) = @ARGV;
my (%changed, $nonText, $files);
for my $f (glob("$old/*.json")) {
    (my $name = $f) =~ s{.*/}{};
    open my $a, '<:raw', $f or die; local $/; my $x = <$a>; close $a;
    open my $b, '<:raw', "$new/$name" or die "$name não existe no novo"; my $y = <$b>; close $b;
    $files++;
    my @tx = $x =~ /("(?:[^"\\]|\\.)*"|-?\d+(?:\.\d+)?(?:[eE][-+]?\d+)?|true|false|null|[{}\[\]:,])/g;
    my @ty = $y =~ /("(?:[^"\\]|\\.)*"|-?\d+(?:\.\d+)?(?:[eE][-+]?\d+)?|true|false|null|[{}\[\]:,])/g;
    if (@tx != @ty) { print "ESTRUTURA DIFERENTE: $name (" . scalar(@tx) . " vs " . scalar(@ty) . " tokens)\n"; $nonText++; next }
    my $key = '';
    for my $i (0..$#tx) {
        my ($p, $q) = ($tx[$i], $ty[$i]);
        if ($i + 1 <= $#tx && $tx[$i + 1] eq ':') { $key = $p; }
        next if $p eq $q;
        if ($p =~ /^"/ && $q =~ /^"/) { $changed{$key}++ }
        else { print "NÃO-TEXTO MUDOU em $name, campo $key: $p -> $q\n"; $nonText++ }
    }
}
print "$files arquivos comparados\n";
print "campos de texto que mudaram: " . join(', ', map { "$_ ($changed{$_})" } sort keys %changed) . "\n";
print $nonText ? "FALHA: algo além de texto mudou\n" : "OK: só texto mudou\n";
